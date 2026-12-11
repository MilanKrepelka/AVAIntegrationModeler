using Ardalis.Result;
using Ardalis.SharedKernel;
using Ardalis.Specification;
using AVAIntegrationModeler.Contracts;
using AVAIntegrationModeler.Contracts.DeploymentReviews;
using AVAIntegrationModeler.Domain.DeploymentAggregate;
using AVAIntegrationModeler.Domain.DeploymentReviewAggregate;
using AVAIntegrationModeler.UseCases.DeploymentReviews.Create;
using AVAIntegrationModeler.UseCases.DeploymentReviews.GetLatest;
using AVAIntegrationModeler.UseCases.DeploymentReviews.List;
using AVAIntegrationModeler.UseCases.DeploymentReviews.UpdateFinding;
using AVAIntegrationModeler.UseCases.Deployments;
using NSubstitute;
using Shouldly;

namespace AVAIntegrationModeler.UseCases.Test.DeploymentReviews;

/// <summary>
/// Pevný čas pro testy handlerů.
/// </summary>
internal sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
{
  /// <inheritdoc/>
  public override DateTimeOffset GetUtcNow() => now;
}

/// <summary>
/// Unit testy pro handlery zhodnocení nasazení.
/// </summary>
public class DeploymentReviewHandlersTests
{
  private static readonly DateTimeOffset Now = new(2026, 12, 11, 10, 0, 0, TimeSpan.Zero);

  private readonly IDeploymentRepository _deploymentRepository = Substitute.For<IDeploymentRepository>();
  private readonly IRepository<DeploymentReview> _reviewRepository = Substitute.For<IRepository<DeploymentReview>>();
  private readonly IReadRepository<DeploymentReview> _readRepository = Substitute.For<IReadRepository<DeploymentReview>>();
  private readonly IDeploymentsQueryService _queryService = Substitute.For<IDeploymentsQueryService>();
  private readonly Deployment _deployment = new Deployment(Guid.NewGuid(), "DEP-001").SetName("Nasazení");

  private CreateDeploymentReviewHandler CreateHandler() => new(_deploymentRepository, _reviewRepository, _queryService, new FixedTimeProvider(Now));
  private UpdateDeploymentReviewFindingHandler UpdateHandler() => new(_deploymentRepository, _reviewRepository, _queryService, new FixedTimeProvider(Now));

  private void ArrangeDeployment(Deployment? deployment)
    => _deploymentRepository.FirstOrDefaultAsync(Arg.Any<ISpecification<Deployment>>(), Arg.Any<CancellationToken>())
      .Returns(deployment);

  private void ArrangeLatest(DeploymentReview? review)
  {
    _reviewRepository.FirstOrDefaultAsync(Arg.Any<ISpecification<DeploymentReview>>(), Arg.Any<CancellationToken>())
      .Returns(review);
    _readRepository.FirstOrDefaultAsync(Arg.Any<ISpecification<DeploymentReview>>(), Arg.Any<CancellationToken>())
      .Returns(review);
  }

  private static DeploymentReviewDTO ReviewDto(params DeploymentReviewFindingDTO[] findings) => new()
  {
    Author = "Claude",
    Verdict = findings.Length == 0 ? ReviewVerdict.Approved : ReviewVerdict.ChangesRequested,
    Summary = "Souhrn",
    Findings = findings.ToList()
  };

  private static DeploymentReviewFindingDTO Finding(string rule, string? model = "Employee", string? field = null) => new()
  {
    RuleCode = rule,
    Severity = ReviewFindingSeverity.Error,
    ModelCode = model,
    FieldName = field,
    Message = $"Nález {rule}",
    Suggestion = "Opravit"
  };

  [Fact]
  public async Task Create_NeexistujiciNasazeni_VratiNotFound()
  {
    ArrangeDeployment(null);

    var result = await CreateHandler().Handle(new CreateDeploymentReviewCommand("DEP-404", ReviewDto()), TestContext.Current.CancellationToken);

    result.Status.ShouldBe(ResultStatus.NotFound);
    await _reviewRepository.DidNotReceive().AddAsync(Arg.Any<DeploymentReview>(), Arg.Any<CancellationToken>());
  }

  [Theory]
  [InlineData("")]
  [InlineData("  ")]
  public async Task Create_PrazdnyKod_VratiInvalid(string code)
  {
    var result = await CreateHandler().Handle(new CreateDeploymentReviewCommand(code, ReviewDto()), TestContext.Current.CancellationToken);
    result.Status.ShouldBe(ResultStatus.Invalid);
  }

  [Fact]
  public async Task Create_NalezBezZpravy_VratiInvalid()
  {
    ArrangeDeployment(_deployment);
    ArrangeLatest(null);
    var bad = Finding("D2") with { Message = " " };

    var result = await CreateHandler().Handle(new CreateDeploymentReviewCommand("DEP-001", ReviewDto(bad)), TestContext.Current.CancellationToken);

    result.Status.ShouldBe(ResultStatus.Invalid);
    await _reviewRepository.DidNotReceive().AddAsync(Arg.Any<DeploymentReview>(), Arg.Any<CancellationToken>());
  }

  [Fact]
  public async Task Create_NeplatnyVerdikt_VratiInvalid()
  {
    var result = await CreateHandler().Handle(
      new CreateDeploymentReviewCommand("DEP-001", ReviewDto() with { Verdict = (ReviewVerdict)99 }), TestContext.Current.CancellationToken);
    result.Status.ShouldBe(ResultStatus.Invalid);
  }

  [Fact]
  public async Task Create_PrvniKolo_UlozeniAInvalidaceCache()
  {
    ArrangeDeployment(_deployment);
    ArrangeLatest(null);

    var result = await CreateHandler().Handle(
      new CreateDeploymentReviewCommand("DEP-001", ReviewDto(Finding("D2", field: "Adress"))), TestContext.Current.CancellationToken);

    result.IsSuccess.ShouldBeTrue();
    result.Value.Round.ShouldBe(1);
    result.Value.DeploymentId.ShouldBe(_deployment.Id);
    result.Value.CreatedAtUtc.ShouldBe(Now.UtcDateTime);
    result.Value.Verdict.ShouldBe(ReviewVerdict.ChangesRequested);
    result.Value.Findings.Single().FieldName.ShouldBe("Adress");
    result.Value.Findings.Single().Status.ShouldBe(ReviewFindingStatus.Open);

    await _reviewRepository.Received(1).AddAsync(Arg.Is<DeploymentReview>(r => r.Round == 1 && r.Findings.Count == 1), Arg.Any<CancellationToken>());
    await _reviewRepository.DidNotReceive().UpdateAsync(Arg.Any<DeploymentReview>(), Arg.Any<CancellationToken>());
    _queryService.Received(1).InvalidateCache(Datasource.Database);
  }

  [Fact]
  public async Task Create_BezAutora_DoplniClaude()
  {
    ArrangeDeployment(_deployment);
    ArrangeLatest(null);

    var result = await CreateHandler().Handle(
      new CreateDeploymentReviewCommand("DEP-001", ReviewDto() with { Author = "" }), TestContext.Current.CancellationToken);

    result.Value.Author.ShouldBe("Claude");
  }

  [Fact]
  public async Task Create_DalsiKolo_ZvysiKolo_VyresiChybejiciAPrevezmeZamitnute()
  {
    ArrangeDeployment(_deployment);
    var previous = new DeploymentReview(Guid.NewGuid(), _deployment.Id, 3, "Claude", ReviewVerdict.ChangesRequested, Now.UtcDateTime.AddDays(-1));
    var fixedFinding = previous.AddFinding(Guid.Empty, "A1", ReviewFindingSeverity.Error, "x").SetModel("Employee", null);
    var dismissed = previous.AddFinding(Guid.Empty, "D2", ReviewFindingSeverity.Warning, "y").SetModel("Employee", null).SetFieldName("Labour");
    previous.ChangeFindingStatus(dismissed.Id, ReviewFindingStatus.Dismissed, "ustálený tvar", Now.UtcDateTime);
    ArrangeLatest(previous);

    var result = await CreateHandler().Handle(
      new CreateDeploymentReviewCommand("DEP-001", ReviewDto(Finding("D2", field: "Labour"), Finding("B1"))), TestContext.Current.CancellationToken);

    result.IsSuccess.ShouldBeTrue();
    result.Value.Round.ShouldBe(4);
    result.Value.Findings.Single(f => f.RuleCode == "D2").Status.ShouldBe(ReviewFindingStatus.Dismissed);
    result.Value.Findings.Single(f => f.RuleCode == "B1").Status.ShouldBe(ReviewFindingStatus.Open);
    fixedFinding.Status.ShouldBe(ReviewFindingStatus.Resolved);

    await _reviewRepository.Received(1).UpdateAsync(previous, Arg.Any<CancellationToken>());
    await _reviewRepository.Received(1).AddAsync(Arg.Is<DeploymentReview>(r => r.Round == 4), Arg.Any<CancellationToken>());
  }

  [Fact]
  public async Task UpdateFinding_ZmeniStav_UlozeniAInvalidaceCache()
  {
    ArrangeDeployment(_deployment);
    var review = new DeploymentReview(Guid.NewGuid(), _deployment.Id, 1, "Claude", ReviewVerdict.ChangesRequested, Now.UtcDateTime);
    var finding = review.AddFinding(Guid.Empty, "D2", ReviewFindingSeverity.Error, "x");
    ArrangeLatest(review);

    var result = await UpdateHandler().Handle(
      new UpdateDeploymentReviewFindingCommand("DEP-001", review.Id, finding.Id, ReviewFindingStatus.Dismissed, "záměr"),
      TestContext.Current.CancellationToken);

    result.IsSuccess.ShouldBeTrue();
    result.Value.Status.ShouldBe(ReviewFindingStatus.Dismissed);
    result.Value.ResolutionNote.ShouldBe("záměr");
    result.Value.StatusChangedAtUtc.ShouldBe(Now.UtcDateTime);
    await _reviewRepository.Received(1).UpdateAsync(review, Arg.Any<CancellationToken>());
    _queryService.Received(1).InvalidateCache(Datasource.Database);
  }

  [Fact]
  public async Task UpdateFinding_NeznamyNalez_VratiNotFound()
  {
    ArrangeDeployment(_deployment);
    ArrangeLatest(new DeploymentReview(Guid.NewGuid(), _deployment.Id, 1, "Claude", ReviewVerdict.Approved, Now.UtcDateTime));

    var result = await UpdateHandler().Handle(
      new UpdateDeploymentReviewFindingCommand("DEP-001", Guid.NewGuid(), Guid.NewGuid(), ReviewFindingStatus.Resolved, null),
      TestContext.Current.CancellationToken);

    result.Status.ShouldBe(ResultStatus.NotFound);
    await _reviewRepository.DidNotReceive().UpdateAsync(Arg.Any<DeploymentReview>(), Arg.Any<CancellationToken>());
  }

  [Fact]
  public async Task UpdateFinding_NeexistujiciZhodnoceni_VratiNotFound()
  {
    ArrangeDeployment(_deployment);
    ArrangeLatest(null);

    var result = await UpdateHandler().Handle(
      new UpdateDeploymentReviewFindingCommand("DEP-001", Guid.NewGuid(), Guid.NewGuid(), ReviewFindingStatus.Resolved, null),
      TestContext.Current.CancellationToken);

    result.Status.ShouldBe(ResultStatus.NotFound);
  }

  [Fact]
  public async Task UpdateFinding_NeplatnyStav_VratiInvalid()
  {
    var result = await UpdateHandler().Handle(
      new UpdateDeploymentReviewFindingCommand("DEP-001", Guid.NewGuid(), Guid.NewGuid(), (ReviewFindingStatus)42, null),
      TestContext.Current.CancellationToken);
    result.Status.ShouldBe(ResultStatus.Invalid);
  }

  [Fact]
  public async Task GetLatest_BezZhodnoceni_VratiNotFound()
  {
    ArrangeDeployment(_deployment);
    ArrangeLatest(null);

    var result = await new GetLatestDeploymentReviewHandler(_deploymentRepository, _readRepository)
      .Handle(new GetLatestDeploymentReviewQuery("DEP-001"), TestContext.Current.CancellationToken);

    result.Status.ShouldBe(ResultStatus.NotFound);
  }

  [Fact]
  public async Task GetLatest_VratiPosledniKoloSeSerazenymiNalezy()
  {
    ArrangeDeployment(_deployment);
    var review = new DeploymentReview(Guid.NewGuid(), _deployment.Id, 2, "Claude", ReviewVerdict.ChangesRequested, Now.UtcDateTime);
    review.AddFinding(Guid.Empty, "I1", ReviewFindingSeverity.Info, "info");
    review.AddFinding(Guid.Empty, "E1", ReviewFindingSeverity.Error, "chyba");
    ArrangeLatest(review);

    var result = await new GetLatestDeploymentReviewHandler(_deploymentRepository, _readRepository)
      .Handle(new GetLatestDeploymentReviewQuery("DEP-001"), TestContext.Current.CancellationToken);

    result.IsSuccess.ShouldBeTrue();
    result.Value.Round.ShouldBe(2);
    result.Value.Findings.Select(f => f.RuleCode).ShouldBe(new[] { "E1", "I1" });
  }

  [Fact]
  public async Task List_NeexistujiciNasazeni_VratiNotFound()
  {
    ArrangeDeployment(null);

    var result = await new ListDeploymentReviewsHandler(_deploymentRepository, _readRepository)
      .Handle(new ListDeploymentReviewsQuery("DEP-404"), TestContext.Current.CancellationToken);

    result.Status.ShouldBe(ResultStatus.NotFound);
  }

  [Fact]
  public async Task List_VratiKolaOdNejnovejsiho()
  {
    ArrangeDeployment(_deployment);
    _readRepository.ListAsync(Arg.Any<ISpecification<DeploymentReview>>(), Arg.Any<CancellationToken>())
      .Returns(new List<DeploymentReview>
      {
        new(Guid.NewGuid(), _deployment.Id, 1, "Claude", ReviewVerdict.ChangesRequested, Now.UtcDateTime),
        new(Guid.NewGuid(), _deployment.Id, 2, "Claude", ReviewVerdict.Approved, Now.UtcDateTime)
      });

    var result = await new ListDeploymentReviewsHandler(_deploymentRepository, _readRepository)
      .Handle(new ListDeploymentReviewsQuery("DEP-001"), TestContext.Current.CancellationToken);

    result.Value.Select(r => r.Round).ShouldBe(new[] { 2, 1 });
  }
}

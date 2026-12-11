using Ardalis.Result;
using Ardalis.SharedKernel;
using Ardalis.Specification;
using AVAIntegrationModeler.Contracts;
using AVAIntegrationModeler.Contracts.DeploymentReviews;
using AVAIntegrationModeler.Contracts.Deployments;
using AVAIntegrationModeler.Domain.DeploymentAggregate;
using AVAIntegrationModeler.Domain.DeploymentReviewAggregate;
using AVAIntegrationModeler.UseCases.DeploymentReviews.Create;
using AVAIntegrationModeler.UseCases.Deployments;
using AVAIntegrationModeler.UseCases.Deployments.CompleteDevelopment;
using AVAIntegrationModeler.UseCases.Deployments.Status;
using AVAIntegrationModeler.UseCases.Test.DeploymentReviews;
using NSubstitute;
using Shouldly;

namespace AVAIntegrationModeler.UseCases.Test.Deployments.Status;

/// <summary>
/// Unit testy změn stavu nasazení – ruční změna a automatické přechody.
/// </summary>
public class DeploymentStatusHandlersTests
{
  private static readonly DateTimeOffset Now = new(2026, 12, 11, 12, 0, 0, TimeSpan.Zero);

  private readonly IDeploymentRepository _repository = Substitute.For<IDeploymentRepository>();
  private readonly IDeploymentsQueryService _queryService = Substitute.For<IDeploymentsQueryService>();
  private readonly Deployment _deployment = new Deployment(Guid.NewGuid(), "DEP-001").SetName("Nasazení");

  private ChangeDeploymentStatusHandler Handler() => new(_repository, _queryService, new FixedTimeProvider(Now));

  private void ArrangeDeployment(Deployment? d)
    => _repository.FirstOrDefaultAsync(Arg.Any<ISpecification<Deployment>>(), Arg.Any<CancellationToken>()).Returns(d);

  private Task AssertNotSaved()
    => _repository.DidNotReceive().ChangeStatusAndSaveAsync(Arg.Any<Deployment>(), Arg.Any<DeploymentStatusChange>(), Arg.Any<CancellationToken>());

  [Fact]
  public async Task RucniZmena_UlozeniStavuAHistorie()
  {
    ArrangeDeployment(_deployment);

    var result = await Handler().Handle(
      new ChangeDeploymentStatusCommand("DEP-001", DeploymentStatus.Deployed, "nasazeno architektem", null),
      TestContext.Current.CancellationToken);

    result.IsSuccess.ShouldBeTrue();
    result.Value.Status.ShouldBe(DeploymentStatus.Deployed);
    result.Value.StatusChangedAtUtc.ShouldBe(Now.UtcDateTime);
    await _repository.Received(1).ChangeStatusAndSaveAsync(_deployment,
      Arg.Is<DeploymentStatusChange>(c => c.FromStatus == DeploymentStatus.HandedOver && c.ToStatus == DeploymentStatus.Deployed
        && c.ChangedBy == "Modeler" && c.Note == "nasazeno architektem" && !c.IsAutomatic),
      Arg.Any<CancellationToken>());
    _queryService.Received(1).InvalidateCache(Datasource.Database);
  }

  [Fact]
  public async Task StejnyStav_NicNeuklada()
  {
    ArrangeDeployment(_deployment);

    var result = await Handler().Handle(new ChangeDeploymentStatusCommand("DEP-001", DeploymentStatus.HandedOver, null, null), TestContext.Current.CancellationToken);

    result.IsSuccess.ShouldBeTrue();
    await AssertNotSaved();
    _queryService.DidNotReceive().InvalidateCache(Arg.Any<Datasource>());
  }

  [Fact]
  public async Task AutomatickyPrechod_ZNepovolenehoStavu_NicNemeni()
  {
    _deployment.ChangeStatus(DeploymentStatus.Deployed, Now.UtcDateTime, "x", null, false);
    ArrangeDeployment(_deployment);

    var result = await Handler().Handle(new ChangeDeploymentStatusCommand(
      "DEP-001", DeploymentStatus.DocumentationReview, "upload", "Modeler", true, DeploymentStatusWorkflow.UploadToAvaPlaceFrom),
      TestContext.Current.CancellationToken);

    result.Value.Status.ShouldBe(DeploymentStatus.Deployed);
    await AssertNotSaved();
  }

  [Fact]
  public async Task AutomatickyPrechod_ZPovolenehoStavu_ZmeniStav()
  {
    ArrangeDeployment(_deployment);

    var result = await Handler().Handle(new ChangeDeploymentStatusCommand(
      "DEP-001", DeploymentStatus.DocumentationReview, "upload", "Modeler", true, DeploymentStatusWorkflow.UploadToAvaPlaceFrom),
      TestContext.Current.CancellationToken);

    result.Value.Status.ShouldBe(DeploymentStatus.DocumentationReview);
    await _repository.Received(1).ChangeStatusAndSaveAsync(_deployment, Arg.Is<DeploymentStatusChange>(c => c.IsAutomatic), Arg.Any<CancellationToken>());
  }

  [Fact]
  public async Task NeexistujiciNasazeni_VratiNotFound()
  {
    ArrangeDeployment(null);
    var result = await Handler().Handle(new ChangeDeploymentStatusCommand("X", DeploymentStatus.Deployed, null, null), TestContext.Current.CancellationToken);
    result.Status.ShouldBe(ResultStatus.NotFound);
  }

  [Fact]
  public async Task NeplatnyStav_VratiInvalid()
  {
    var result = await Handler().Handle(new ChangeDeploymentStatusCommand("DEP-001", (DeploymentStatus)42, null, null), TestContext.Current.CancellationToken);
    result.Status.ShouldBe(ResultStatus.Invalid);
  }

  [Theory]
  [InlineData(ReviewVerdict.ChangesRequested, DeploymentStatus.ChangesRequested)]
  [InlineData(ReviewVerdict.Approved, DeploymentStatus.HandedOver)]
  public async Task Zhodnoceni_KOprave_PrepneStav(ReviewVerdict verdict, DeploymentStatus expected)
  {
    ArrangeDeployment(_deployment);
    var reviews = Substitute.For<IRepository<DeploymentReview>>();
    var handler = new CreateDeploymentReviewHandler(_repository, reviews, _queryService, new FixedTimeProvider(Now));
    var findings = verdict == ReviewVerdict.ChangesRequested
      ? new List<DeploymentReviewFindingDTO> { new() { RuleCode = "D2", Severity = ReviewFindingSeverity.Error, Message = "x" } }
      : [];

    await handler.Handle(new CreateDeploymentReviewCommand("DEP-001", new DeploymentReviewDTO { Author = "Claude", Verdict = verdict, Findings = findings }),
      TestContext.Current.CancellationToken);

    _deployment.Status.ShouldBe(expected);
    if (verdict == ReviewVerdict.ChangesRequested)
      await _repository.Received(1).ChangeStatusAndSaveAsync(_deployment,
        Arg.Is<DeploymentStatusChange>(c => c.IsAutomatic && c.ChangedBy == "Claude" && c.Note!.Contains("kolo 1")), Arg.Any<CancellationToken>());
    else
      await AssertNotSaved();
  }

  [Fact]
  public async Task Zhodnoceni_KOprave_NasazenehoNasazeni_StavNemeni()
  {
    _deployment.ChangeStatus(DeploymentStatus.Deployed, Now.UtcDateTime, "x", null, false);
    ArrangeDeployment(_deployment);
    var handler = new CreateDeploymentReviewHandler(_repository, Substitute.For<IRepository<DeploymentReview>>(), _queryService, new FixedTimeProvider(Now));

    await handler.Handle(new CreateDeploymentReviewCommand("DEP-001", new DeploymentReviewDTO
    {
      Verdict = ReviewVerdict.ChangesRequested,
      Findings = [new() { RuleCode = "D2", Severity = ReviewFindingSeverity.Error, Message = "x" }]
    }), TestContext.Current.CancellationToken);

    _deployment.Status.ShouldBe(DeploymentStatus.Deployed);
    await AssertNotSaved();
  }

  [Fact]
  public async Task UkonceniVyvoje_PrepneNaUArchitekta()
  {
    ArrangeDeployment(_deployment);

    var result = await new CompleteDeploymentDevelopmentHandler(_repository, _queryService)
      .Handle(new CompleteDeploymentDevelopmentCommand("DEP-001"), TestContext.Current.CancellationToken);

    result.Value.Status.ShouldBe(DeploymentStatus.WithArchitect);
    result.Value.StatusChangedAtUtc.ShouldBe(result.Value.LastDeploymentDateTime);
    await _repository.Received(1).ChangeStatusAndSaveAsync(_deployment,
      Arg.Is<DeploymentStatusChange>(c => c.ToStatus == DeploymentStatus.WithArchitect && c.IsAutomatic), Arg.Any<CancellationToken>());
  }

  [Fact]
  public async Task UkonceniVyvoje_UzNasazeneho_StavNemeni()
  {
    _deployment.ChangeStatus(DeploymentStatus.Deployed, Now.UtcDateTime, "x", null, false);
    ArrangeDeployment(_deployment);

    var result = await new CompleteDeploymentDevelopmentHandler(_repository, _queryService)
      .Handle(new CompleteDeploymentDevelopmentCommand("DEP-001"), TestContext.Current.CancellationToken);

    result.Value.Status.ShouldBe(DeploymentStatus.Deployed);
    await AssertNotSaved();
  }

  [Fact]
  public async Task Historie_VratiZmenyOdNejnovejsi()
  {
    ArrangeDeployment(_deployment);
    var c1 = _deployment.ChangeStatus(DeploymentStatus.ChangesRequested, Now.UtcDateTime, "Claude", null, true)!;
    var c2 = _deployment.ChangeStatus(DeploymentStatus.HandedOver, Now.UtcDateTime.AddHours(1), "Modeler", null, false)!;
    var history = Substitute.For<IReadRepository<DeploymentStatusChange>>();
    history.ListAsync(Arg.Any<ISpecification<DeploymentStatusChange>>(), Arg.Any<CancellationToken>()).Returns([c1, c2]);

    var result = await new GetDeploymentStatusHistoryHandler(_repository, history)
      .Handle(new GetDeploymentStatusHistoryQuery("DEP-001"), TestContext.Current.CancellationToken);

    result.Value.Select(c => c.ToStatus).ShouldBe(new[] { DeploymentStatus.HandedOver, DeploymentStatus.ChangesRequested });
  }
}

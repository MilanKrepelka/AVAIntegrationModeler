using AVAIntegrationModeler.Contracts;
using AVAIntegrationModeler.Contracts.DeploymentReviews;
using AVAIntegrationModeler.Domain.DeploymentAggregate;
using AVAIntegrationModeler.Domain.DeploymentReviewAggregate;
using AVAIntegrationModeler.Infrastructure.Data;
using AVAIntegrationModeler.Infrastructure.Data.Queries;
using AVAIntegrationModeler.UseCases.DeploymentReviews.Create;
using AVAIntegrationModeler.UseCases.DeploymentReviews.UpdateFinding;
using AVAIntegrationModeler.UseCases.Deployments.CompleteDevelopment;
using AVAIntegrationModeler.UseCases.Deployments.Status;
using AVAIntegrationModeler.Contracts.Deployments;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Shouldly;

namespace AVAIntegrationModeler.Infrastructure.Test.Data;

/// <summary>
/// Integrační testy zhodnocení nasazení nad SQLite (in-memory): uložení, kola, automatické vyřešení,
/// kaskádové mazání a souhrn posledního zhodnocení v <see cref="DeploymentsQueryService"/>.
/// </summary>
public class DeploymentReviewPersistenceTests : IAsyncLifetime, IAsyncDisposable
{
  private readonly SqliteConnection _connection = new("DataSource=:memory:");
  private AppDbContext _db = null!;
  private MemoryCache _cache = null!;
  private Deployment _deployment = null!;

  /// <inheritdoc/>
  public async ValueTask InitializeAsync()
  {
    await _connection.OpenAsync(TestContext.Current.CancellationToken);
    _db = CreateContext();
    await _db.Database.EnsureCreatedAsync(TestContext.Current.CancellationToken);
    _cache = new MemoryCache(new MemoryCacheOptions());

    _deployment = new Deployment(Guid.NewGuid(), "DEP-REV").SetName("Nasazení se zhodnocením");
    _db.Deployments.Add(_deployment);
    await _db.SaveChangesAsync(TestContext.Current.CancellationToken);
  }

  /// <inheritdoc/>
  public async ValueTask DisposeAsync()
  {
    await _db.DisposeAsync();
    _cache.Dispose();
    await _connection.DisposeAsync();
  }

  private AppDbContext CreateContext() => new InMemorySqliteAppDbContext(_connection);

  /// <summary>
  /// AppDbContext nad sdíleným SQLite připojením v paměti. AppDbContext předané options nepoužívá
  /// (v OnConfiguring vždy otevírá soubor app.db), proto se připojení nastavuje přepsáním OnConfiguring.
  /// </summary>
  private sealed class InMemorySqliteAppDbContext(SqliteConnection connection)
    : AppDbContext(new DbContextOptionsBuilder<AppDbContext>().Options, null)
  {
    /// <inheritdoc/>
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
      => optionsBuilder.UseSqlite(connection);
  }

  private CreateDeploymentReviewHandler CreateHandler(AppDbContext db)
    => new(new DeploymentRepository(db), new EfRepository<DeploymentReview>(db), new DeploymentsQueryService(db, _cache), TimeProvider.System);

  private static DeploymentReviewFindingDTO Finding(string rule, string model = "Employee") => new()
  {
    RuleCode = rule,
    Severity = ReviewFindingSeverity.Error,
    ModelCode = model,
    Message = $"Nález {rule}"
  };

  private static DeploymentReviewDTO Review(params DeploymentReviewFindingDTO[] findings) => new()
  {
    Author = "Claude",
    Verdict = findings.Length == 0 ? ReviewVerdict.Approved : ReviewVerdict.ChangesRequested,
    Findings = findings.ToList()
  };

  [Fact]
  public async Task DveKola_UlozeniKolAAutomatickeVyreseniVDatabazi()
  {
    var ct = TestContext.Current.CancellationToken;
    await using (var db = CreateContext())
    {
      var first = await CreateHandler(db).Handle(new CreateDeploymentReviewCommand("DEP-REV", Review(Finding("A1"), Finding("B1"))), ct);
      first.IsSuccess.ShouldBeTrue();
    }

    await using (var db = CreateContext())
    {
      var second = await CreateHandler(db).Handle(new CreateDeploymentReviewCommand("DEP-REV", Review(Finding("B1"))), ct);
      second.IsSuccess.ShouldBeTrue();
      second.Value.Round.ShouldBe(2);
    }

    await using var check = CreateContext();
    var reviews = await check.DeploymentReviews.Include(r => r.Findings).OrderBy(r => r.Round).ToListAsync(ct);
    reviews.Count.ShouldBe(2);
    reviews[0].Findings.Single(f => f.RuleCode == "A1").Status.ShouldBe(ReviewFindingStatus.Resolved);
    reviews[0].Findings.Single(f => f.RuleCode == "B1").Status.ShouldBe(ReviewFindingStatus.Open);
    reviews[1].Findings.Single().Status.ShouldBe(ReviewFindingStatus.Open);
  }

  [Fact]
  public async Task ZmenaStavuNalezu_SeUlozi()
  {
    var ct = TestContext.Current.CancellationToken;
    DeploymentReviewDTO created;
    await using (var db = CreateContext())
      created = (await CreateHandler(db).Handle(new CreateDeploymentReviewCommand("DEP-REV", Review(Finding("A1"))), ct)).Value;

    await using (var db = CreateContext())
    {
      var handler = new UpdateDeploymentReviewFindingHandler(
        new DeploymentRepository(db), new EfRepository<DeploymentReview>(db), new DeploymentsQueryService(db, _cache), TimeProvider.System);
      var result = await handler.Handle(new UpdateDeploymentReviewFindingCommand(
        "DEP-REV", created.Id, created.Findings[0].Id, ReviewFindingStatus.Dismissed, "záměr"), ct);
      result.IsSuccess.ShouldBeTrue();
    }

    await using var check = CreateContext();
    var finding = await check.DeploymentReviewFindings.SingleAsync(ct);
    finding.Status.ShouldBe(ReviewFindingStatus.Dismissed);
    finding.ResolutionNote.ShouldBe("záměr");
  }

  [Fact]
  public async Task QueryService_DoplniSouhrnPoslednihoZhodnoceni()
  {
    var ct = TestContext.Current.CancellationToken;
    await using (var db = CreateContext())
    {
      await CreateHandler(db).Handle(new CreateDeploymentReviewCommand("DEP-REV", Review(Finding("A1"), Finding("B1"))), ct);
      await CreateHandler(db).Handle(new CreateDeploymentReviewCommand("DEP-REV", Review(Finding("B1"))), ct);
    }
    var other = new Deployment(Guid.NewGuid(), "DEP-NONE").SetName("Bez zhodnocení");
    _db.Deployments.Add(other);
    await _db.SaveChangesAsync(ct);

    var sut = new DeploymentsQueryService(_db, _cache);
    sut.InvalidateCache(Datasource.Database);

    var list = (await sut.ListAsync()).ToDictionary(d => d.Code);
    list["DEP-REV"].LatestReviewRound.ShouldBe(2);
    list["DEP-REV"].LatestReviewVerdict.ShouldBe(ReviewVerdict.ChangesRequested);
    list["DEP-REV"].LatestReviewOpenFindings.ShouldBe(1);
    list["DEP-REV"].LatestReviewAtUtc.ShouldNotBeNull();
    list["DEP-NONE"].LatestReviewVerdict.ShouldBeNull();
    list["DEP-NONE"].LatestReviewOpenFindings.ShouldBeNull();

    var single = await sut.GetDeployment("DEP-REV", ct);
    single.LatestReviewRound.ShouldBe(2);
  }

  [Fact]
  public async Task SmazaniNasazeni_SmazeIZhodnoceni()
  {
    var ct = TestContext.Current.CancellationToken;
    await using (var db = CreateContext())
      await CreateHandler(db).Handle(new CreateDeploymentReviewCommand("DEP-REV", Review(Finding("A1"))), ct);

    await _db.Deployments.Where(d => d.Id == _deployment.Id).ExecuteDeleteAsync(ct);

    (await _db.DeploymentReviews.CountAsync(ct)).ShouldBe(0);
    (await _db.DeploymentReviewFindings.CountAsync(ct)).ShouldBe(0);
  }

  [Fact]
  public async Task ZhodnoceniKOprave_UlozStavNasazeniAHistorii()
  {
    var ct = TestContext.Current.CancellationToken;
    await using (var db = CreateContext())
      await CreateHandler(db).Handle(new CreateDeploymentReviewCommand("DEP-REV", Review(Finding("A1"))), ct);

    await using var check = CreateContext();
    var deployment = await check.Deployments.SingleAsync(d => d.Id == _deployment.Id, ct);
    deployment.Status.ShouldBe(DeploymentStatus.ChangesRequested);
    deployment.StatusChangedAtUtc.ShouldNotBeNull();
    var change = await check.DeploymentStatusChanges.SingleAsync(ct);
    change.FromStatus.ShouldBe(DeploymentStatus.HandedOver);
    change.ToStatus.ShouldBe(DeploymentStatus.ChangesRequested);
    change.IsAutomatic.ShouldBeTrue();
  }

  [Fact]
  public async Task UkonceniVyvojeARucniZmena_UlozStavyIHistorii()
  {
    var ct = TestContext.Current.CancellationToken;
    await using (var db = CreateContext())
    {
      var complete = await new CompleteDeploymentDevelopmentHandler(new DeploymentRepository(db), new DeploymentsQueryService(db, _cache))
        .Handle(new CompleteDeploymentDevelopmentCommand("DEP-REV"), ct);
      complete.Value.Status.ShouldBe(DeploymentStatus.WithArchitect);
    }

    await using (var db = CreateContext())
    {
      var manual = await new ChangeDeploymentStatusHandler(new DeploymentRepository(db), new DeploymentsQueryService(db, _cache), TimeProvider.System)
        .Handle(new ChangeDeploymentStatusCommand("DEP-REV", DeploymentStatus.Deployed, "nasazeno", "Modeler"), ct);
      manual.IsSuccess.ShouldBeTrue();
      manual.Value.Status.ShouldBe(DeploymentStatus.Deployed); // vrácené DTO nese nový stav
    }

    await using var check = CreateContext();
    var deployment = await check.Deployments.SingleAsync(d => d.Id == _deployment.Id, ct);
    deployment.Status.ShouldBe(DeploymentStatus.Deployed);
    deployment.LastDeploymentDateTime.ShouldNotBeNull();

    var history = await new GetDeploymentStatusHistoryHandler(new DeploymentRepository(check), new EfRepository<DeploymentStatusChange>(check))
      .Handle(new GetDeploymentStatusHistoryQuery("DEP-REV"), ct);
    history.Value.Select(h => h.ToStatus).ShouldBe(new[] { DeploymentStatus.Deployed, DeploymentStatus.WithArchitect });
    history.Value[0].IsAutomatic.ShouldBeFalse();
    history.Value[1].IsAutomatic.ShouldBeTrue();

    var dto = await new DeploymentsQueryService(check, new MemoryCache(new MemoryCacheOptions())).GetDeployment("DEP-REV", ct);
    dto.Status.ShouldBe(DeploymentStatus.Deployed);
  }

  [Fact]
  public async Task DuplicitniKolo_PorusiUnikatniIndex()
  {
    var ct = TestContext.Current.CancellationToken;
    _db.DeploymentReviews.Add(new DeploymentReview(Guid.NewGuid(), _deployment.Id, 1, "Claude", ReviewVerdict.Approved, DateTime.UtcNow));
    _db.DeploymentReviews.Add(new DeploymentReview(Guid.NewGuid(), _deployment.Id, 1, "Claude", ReviewVerdict.Approved, DateTime.UtcNow));

    await Should.ThrowAsync<DbUpdateException>(() => _db.SaveChangesAsync(ct));
  }
}

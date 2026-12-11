using AVAIntegrationModeler.Domain.AreaAggregate;
using AVAIntegrationModeler.Domain.AreaAggregate.Specifications;
using AVAIntegrationModeler.Domain.DeploymentAggregate;
using AVAIntegrationModeler.Domain.DeploymentAggregate.Specifications;
using AVAIntegrationModeler.Infrastructure.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Shouldly;

namespace AVAIntegrationModeler.Infrastructure.Test.Data;

/// <summary>
/// Integrační testy vyhledávání podle kódu nad SQLite (in-memory). SQLite funkce UPPER převádí jen písmena bez
/// diakritiky, kdežto .NET ToUpper i s diakritikou – kód s diakritikou proto musí najít přesná shoda.
/// </summary>
public class CodeLookupSqliteTests : IAsyncLifetime, IAsyncDisposable
{
  private readonly SqliteConnection _connection = new("DataSource=:memory:");
  private AppDbContext _db = null!;

  /// <inheritdoc/>
  public async ValueTask InitializeAsync()
  {
    var ct = TestContext.Current.CancellationToken;
    await _connection.OpenAsync(ct);
    _db = new InMemorySqliteAppDbContext(_connection);
    await _db.Database.EnsureCreatedAsync(ct);

    _db.Deployments.Add(new Deployment(Guid.NewGuid(), "Test změna organizace").SetName("Diakritika"));
    _db.Deployments.Add(new Deployment(Guid.NewGuid(), "AVM-125").SetName("ASCII"));
    _db.Areas.Add(new Area(Guid.NewGuid(), "Účetnictví", "Účetnictví"));
    await _db.SaveChangesAsync(ct);
  }

  /// <inheritdoc/>
  public async ValueTask DisposeAsync()
  {
    await _db.DisposeAsync();
    await _connection.DisposeAsync();
  }

  [Fact]
  public async Task DeploymentByCodeSpec_KodSDiakritikou_NajdePresnouShodu()
    => (await new EfRepository<Deployment>(_db).FirstOrDefaultAsync(new DeploymentByCodeSpec("Test změna organizace"), TestContext.Current.CancellationToken))
      .ShouldNotBeNull();

  [Fact]
  public async Task DeploymentByCodeSpec_KodSDiakritikouVJineVelikosti_NenajdeSe()
    // Zdokumentované omezení: SQLite neporovná velikost písmen s diakritikou (ě × Ě).
    => (await new EfRepository<Deployment>(_db).FirstOrDefaultAsync(new DeploymentByCodeSpec("TEST ZMĚNA ORGANIZACE"), TestContext.Current.CancellationToken))
      .ShouldBeNull();

  [Theory]
  [InlineData("AVM-125")]
  [InlineData("avm-125")]
  public async Task DeploymentByCodeSpec_AsciiKodBezOhleduNaVelikost(string code)
    => (await new EfRepository<Deployment>(_db).FirstOrDefaultAsync(new DeploymentByCodeSpec(code), TestContext.Current.CancellationToken))
      .ShouldNotBeNull();

  [Fact]
  public async Task AreaByCodeSpec_KodSDiakritikou()
    => (await new EfRepository<Area>(_db).FirstOrDefaultAsync(new AreaByCodeSpec("Účetnictví"), TestContext.Current.CancellationToken))
      .ShouldNotBeNull();

  /// <summary>
  /// AppDbContext nad sdíleným SQLite připojením v paměti (AppDbContext ignoruje předané options).
  /// </summary>
  private sealed class InMemorySqliteAppDbContext(SqliteConnection connection)
    : AppDbContext(new DbContextOptionsBuilder<AppDbContext>().Options, null)
  {
    /// <inheritdoc/>
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
      => optionsBuilder.UseSqlite(connection);
  }
}

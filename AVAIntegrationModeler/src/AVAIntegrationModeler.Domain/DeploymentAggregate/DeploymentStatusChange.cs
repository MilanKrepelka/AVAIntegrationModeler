using AVAIntegrationModeler.Contracts.Deployments;

namespace AVAIntegrationModeler.Domain.DeploymentAggregate;

/// <summary>
/// Záznam historie změn stavu nasazení. Samostatný aggregate root – vzniká jen přes <see cref="Deployment.ChangeStatus"/>
/// a už se nemění.
/// </summary>
public class DeploymentStatusChange : DomainEntityBase<Guid>, IAggregateRoot
{
  /// <summary>
  /// Privátní konstruktor pro EF Core.
  /// </summary>
  private DeploymentStatusChange() { }

  /// <summary>
  /// Vytvoří záznam o změně stavu.
  /// </summary>
  internal DeploymentStatusChange(
    Guid id, Guid deploymentId, DeploymentStatus fromStatus, DeploymentStatus toStatus,
    DateTime changedAtUtc, string changedBy, string? note, bool isAutomatic)
  {
    Id = id == Guid.Empty ? Guid.NewGuid() : id;
    DeploymentId = Guard.Against.Default(deploymentId, nameof(deploymentId));
    FromStatus = fromStatus;
    ToStatus = toStatus;
    ChangedAtUtc = changedAtUtc;
    ChangedBy = string.IsNullOrWhiteSpace(changedBy) ? "Modeler" : changedBy.Trim();
    Note = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
    IsAutomatic = isAutomatic;
  }

  /// <summary>Identifikátor nasazení.</summary>
  public Guid DeploymentId { get; private set; }

  /// <summary>Původní stav.</summary>
  public DeploymentStatus FromStatus { get; private set; }

  /// <summary>Nový stav.</summary>
  public DeploymentStatus ToStatus { get; private set; }

  /// <summary>Okamžik změny (UTC).</summary>
  public DateTime ChangedAtUtc { get; private set; }

  /// <summary>Kdo stav změnil.</summary>
  public string ChangedBy { get; private set; } = string.Empty;

  /// <summary>Poznámka ke změně.</summary>
  public string? Note { get; private set; }

  /// <summary>True = automatická změna, false = ruční.</summary>
  public bool IsAutomatic { get; private set; }
}

using AVAIntegrationModeler.Contracts.Deployments;
using AVAIntegrationModeler.Domain.DeploymentAggregate;

namespace AVAIntegrationModeler.UseCases.Deployments.Status;

/// <summary>
/// Pravidla automatických přechodů stavu nasazení a jejich provedení.
/// Ruční změna je povolená z libovolného stavu do libovolného jiného; automatická jen ze stavů uvedených u přechodu.
/// </summary>
public static class DeploymentStatusWorkflow
{
  /// <summary>Ze kterých stavů přepne zhodnocení s verdiktem K opravě nasazení do stavu <see cref="DeploymentStatus.ChangesRequested"/>.</summary>
  public static readonly IReadOnlySet<DeploymentStatus> ReviewChangesRequestedFrom = new HashSet<DeploymentStatus>
  {
    DeploymentStatus.HandedOver, DeploymentStatus.DocumentationReview, DeploymentStatus.ApprovedByAnalyst
  };

  /// <summary>Ze kterých stavů přepne úspěšné nahrání do AVAPlace nasazení do stavu <see cref="DeploymentStatus.DocumentationReview"/>.</summary>
  public static readonly IReadOnlySet<DeploymentStatus> UploadToAvaPlaceFrom = new HashSet<DeploymentStatus>
  {
    DeploymentStatus.HandedOver, DeploymentStatus.ChangesRequested
  };

  /// <summary>Ze kterých stavů přepne ukončení vývoje nasazení do stavu <see cref="DeploymentStatus.WithArchitect"/>.</summary>
  public static readonly IReadOnlySet<DeploymentStatus> CompleteDevelopmentFrom = new HashSet<DeploymentStatus>
  {
    DeploymentStatus.HandedOver, DeploymentStatus.ChangesRequested, DeploymentStatus.DocumentationReview, DeploymentStatus.ApprovedByAnalyst
  };

  /// <summary>
  /// Změní stav nasazení a uloží ho i se záznamem do historie.
  /// </summary>
  /// <param name="repository">Repozitář nasazení.</param>
  /// <param name="deployment">Nasazení.</param>
  /// <param name="target">Cílový stav.</param>
  /// <param name="changedAtUtc">Okamžik změny (UTC).</param>
  /// <param name="changedBy">Kdo stav mění.</param>
  /// <param name="note">Poznámka.</param>
  /// <param name="isAutomatic">Zda jde o automatický přechod.</param>
  /// <param name="allowedFrom">Povolené výchozí stavy (null = libovolný).</param>
  /// <param name="ct">Token zrušení.</param>
  /// <returns>Záznam o změně, nebo null, pokud se stav neměnil (už je cílový, nebo výchozí stav není povolený).</returns>
  public static async Task<DeploymentStatusChange?> ApplyAsync(
    IDeploymentRepository repository,
    Deployment deployment,
    DeploymentStatus target,
    DateTime changedAtUtc,
    string changedBy,
    string? note,
    bool isAutomatic,
    IReadOnlySet<DeploymentStatus>? allowedFrom,
    CancellationToken ct)
  {
    Guard.Against.Null(repository, nameof(repository));
    Guard.Against.Null(deployment, nameof(deployment));

    if (allowedFrom is not null && !allowedFrom.Contains(deployment.Status))
      return null;

    var change = deployment.ChangeStatus(target, changedAtUtc, changedBy, note, isAutomatic);
    if (change is null)
      return null;

    await repository.ChangeStatusAndSaveAsync(deployment, change, ct);
    return change;
  }

  /// <summary>
  /// Převede záznam o změně stavu na DTO.
  /// </summary>
  public static DeploymentStatusChangeDTO MapToDTO(DeploymentStatusChange change) => new()
  {
    Id = change.Id,
    DeploymentId = change.DeploymentId,
    FromStatus = change.FromStatus,
    ToStatus = change.ToStatus,
    ChangedAtUtc = change.ChangedAtUtc,
    ChangedBy = change.ChangedBy,
    Note = change.Note,
    IsAutomatic = change.IsAutomatic
  };
}

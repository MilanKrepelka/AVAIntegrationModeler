namespace AVAIntegrationModeler.Domain.DeploymentAggregate.Specifications;

/// <summary>
/// Specifikace: historie změn stavu nasazení od nejnovější.
/// </summary>
public sealed class DeploymentStatusHistorySpec : Specification<DeploymentStatusChange>
{
  /// <summary>
  /// Vytvoří specifikaci.
  /// </summary>
  /// <param name="deploymentId">Identifikátor nasazení.</param>
  public DeploymentStatusHistorySpec(Guid deploymentId)
  {
    Query
      .Where(c => c.DeploymentId == deploymentId)
      .OrderByDescending(c => c.ChangedAtUtc);
  }
}

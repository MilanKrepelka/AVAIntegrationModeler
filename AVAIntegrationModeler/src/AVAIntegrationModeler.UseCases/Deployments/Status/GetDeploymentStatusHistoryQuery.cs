using AVAIntegrationModeler.Contracts.Deployments;

namespace AVAIntegrationModeler.UseCases.Deployments.Status;

/// <summary>
/// Dotaz: historie změn stavu nasazení (od nejnovější).
/// </summary>
/// <param name="DeploymentCode">Kód nasazení.</param>
public record GetDeploymentStatusHistoryQuery(string DeploymentCode)
  : Ardalis.SharedKernel.IQuery<Result<List<DeploymentStatusChangeDTO>>>;

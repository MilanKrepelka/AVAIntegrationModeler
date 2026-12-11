using AVAIntegrationModeler.Contracts.Deployments;
using AVAIntegrationModeler.Domain.DeploymentAggregate;
using AVAIntegrationModeler.Domain.DeploymentAggregate.Specifications;

namespace AVAIntegrationModeler.UseCases.Deployments.Status;

/// <summary>
/// Handler dotazu <see cref="GetDeploymentStatusHistoryQuery"/>.
/// </summary>
public class GetDeploymentStatusHistoryHandler(
  IDeploymentRepository deploymentRepository,
  IReadRepository<DeploymentStatusChange> historyRepository
) : IQueryHandler<GetDeploymentStatusHistoryQuery, Result<List<DeploymentStatusChangeDTO>>>
{
  /// <inheritdoc/>
  public async Task<Result<List<DeploymentStatusChangeDTO>>> Handle(GetDeploymentStatusHistoryQuery request, CancellationToken cancellationToken)
  {
    if (string.IsNullOrWhiteSpace(request.DeploymentCode))
      return Result<List<DeploymentStatusChangeDTO>>.NotFound();

    var deployment = await deploymentRepository.FirstOrDefaultAsync(new DeploymentByCodeSpec(request.DeploymentCode), cancellationToken);
    if (deployment is null)
      return Result<List<DeploymentStatusChangeDTO>>.NotFound();

    var changes = await historyRepository.ListAsync(new DeploymentStatusHistorySpec(deployment.Id), cancellationToken);
    return Result<List<DeploymentStatusChangeDTO>>.Success(
      changes.OrderByDescending(c => c.ChangedAtUtc).Select(DeploymentStatusWorkflow.MapToDTO).ToList());
  }
}

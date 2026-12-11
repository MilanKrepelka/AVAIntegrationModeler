using AVAIntegrationModeler.Contracts;
using AVAIntegrationModeler.Contracts.DTO;
using AVAIntegrationModeler.Domain.DeploymentAggregate.Specifications;
using AVAIntegrationModeler.UseCases.Deployments.Mapping;

namespace AVAIntegrationModeler.UseCases.Deployments.Status;

/// <summary>
/// Handler příkazu <see cref="ChangeDeploymentStatusCommand"/>. Pokud se stav nemění (stejný stav nebo nepovolený
/// výchozí stav u automatického přechodu), vrací úspěch s nezměněným nasazením.
/// </summary>
public class ChangeDeploymentStatusHandler(
  IDeploymentRepository repository,
  IDeploymentsQueryService queryService,
  TimeProvider timeProvider
) : ICommandHandler<ChangeDeploymentStatusCommand, Result<DeploymentDTO>>
{
  /// <inheritdoc/>
  public async Task<Result<DeploymentDTO>> Handle(ChangeDeploymentStatusCommand request, CancellationToken cancellationToken)
  {
    if (!Enum.IsDefined(request.Status))
      return Result<DeploymentDTO>.Invalid(new ValidationError
      {
        Identifier = nameof(request.Status),
        ErrorMessage = "Neplatný stav nasazení."
      });

    if (string.IsNullOrWhiteSpace(request.DeploymentCode))
      return Result<DeploymentDTO>.NotFound();

    var deployment = await repository.FirstOrDefaultAsync(new DeploymentByCodeSpec(request.DeploymentCode), cancellationToken);
    if (deployment is null)
      return Result<DeploymentDTO>.NotFound();

    var change = await DeploymentStatusWorkflow.ApplyAsync(
      repository, deployment, request.Status, timeProvider.GetUtcNow().UtcDateTime,
      request.ChangedBy ?? "Modeler", request.Note, request.IsAutomatic, request.AllowedFrom, cancellationToken);

    if (change is not null)
      queryService.InvalidateCache(Datasource.Database);

    return Result<DeploymentDTO>.Success(DeploymentMapper.MapToDTO(deployment)!);
  }
}

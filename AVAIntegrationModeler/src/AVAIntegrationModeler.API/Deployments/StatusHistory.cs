using AVAIntegrationModeler.Contracts.Deployments;
using AVAIntegrationModeler.UseCases.Deployments.Status;

namespace AVAIntegrationModeler.API.Deployments;

/// <summary>
/// Vrátí historii změn stavu nasazení (od nejnovější).
/// </summary>
public class GetDeploymentStatusHistoryEndpoint(IMediator mediator)
  : Endpoint<GetDeploymentStatusHistoryRequest, DeploymentStatusHistoryResponse>
{
  /// <inheritdoc/>
  public override void Configure()
  {
    Get(GetDeploymentStatusHistoryRequest.Route);
    AllowAnonymous();
    Summary(s => s.Summary = "Vrátí historii změn stavu nasazení (od nejnovější).");
  }

  /// <inheritdoc/>
  public override async Task HandleAsync(GetDeploymentStatusHistoryRequest request, CancellationToken cancellationToken)
  {
    var result = await mediator.Send(new GetDeploymentStatusHistoryQuery(request.DeploymentCode), cancellationToken);
    if (result.Status == ResultStatus.NotFound)
    {
      await SendNotFoundAsync(cancellationToken);
      return;
    }
    await SendOkAsync(new DeploymentStatusHistoryResponse { Changes = result.Value }, cancellationToken);
  }
}

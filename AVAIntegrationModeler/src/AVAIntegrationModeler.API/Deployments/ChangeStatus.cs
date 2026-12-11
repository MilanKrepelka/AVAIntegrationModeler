using AVAIntegrationModeler.Contracts.DTO;
using AVAIntegrationModeler.UseCases.Deployments.Status;

namespace AVAIntegrationModeler.API.Deployments;

/// <summary>
/// Ručně změní stav nasazení (z libovolného stavu do libovolného jiného) a zapíše změnu do historie.
/// </summary>
public class ChangeDeploymentStatusEndpoint(IMediator mediator)
  : Endpoint<ChangeDeploymentStatusRequest, DeploymentDTO>
{
  /// <inheritdoc/>
  public override void Configure()
  {
    Put(ChangeDeploymentStatusRequest.Route);
    AllowAnonymous();
    Summary(s => s.Summary = "Ručně změní stav nasazení a zapíše změnu do historie.");
  }

  /// <inheritdoc/>
  public override async Task HandleAsync(ChangeDeploymentStatusRequest request, CancellationToken cancellationToken)
  {
    var result = await mediator.Send(new ChangeDeploymentStatusCommand(
      request.DeploymentCode, request.Status, request.Note, request.ChangedBy), cancellationToken);

    if (result.Status == ResultStatus.NotFound)
    {
      await SendNotFoundAsync(cancellationToken);
      return;
    }

    if (result.Status == ResultStatus.Invalid)
    {
      foreach (var error in result.ValidationErrors)
        AddError(error.Identifier ?? "Status", error.ErrorMessage);
      await SendErrorsAsync(400, cancellationToken);
      return;
    }

    await SendOkAsync(result.Value, cancellationToken);
  }
}

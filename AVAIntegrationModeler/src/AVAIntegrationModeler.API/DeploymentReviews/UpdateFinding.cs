using AVAIntegrationModeler.Contracts.DeploymentReviews;
using AVAIntegrationModeler.UseCases.DeploymentReviews.UpdateFinding;

namespace AVAIntegrationModeler.API.DeploymentReviews;

/// <summary>
/// Změní stav nálezu zhodnocení (analytik označí nález jako vyřešený, zamítnutý nebo znovu otevřený).
/// </summary>
public class UpdateDeploymentReviewFindingEndpoint(IMediator mediator)
  : Endpoint<UpdateDeploymentReviewFindingRequest, DeploymentReviewFindingDTO>
{
  /// <inheritdoc/>
  public override void Configure()
  {
    Put(UpdateDeploymentReviewFindingRequest.Route);
    AllowAnonymous();
    Summary(s => s.Summary = "Změní stav nálezu zhodnocení nasazení.");
  }

  /// <inheritdoc/>
  public override async Task HandleAsync(UpdateDeploymentReviewFindingRequest request, CancellationToken cancellationToken)
  {
    var result = await mediator.Send(new UpdateDeploymentReviewFindingCommand(
      request.DeploymentCode, request.ReviewId, request.FindingId, request.Status, request.ResolutionNote), cancellationToken);
    await DeploymentReviewResponses.SendAsync(this, result, cancellationToken);
  }
}

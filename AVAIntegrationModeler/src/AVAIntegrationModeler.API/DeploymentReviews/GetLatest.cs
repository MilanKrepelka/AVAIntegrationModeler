using AVAIntegrationModeler.Contracts.DeploymentReviews;
using AVAIntegrationModeler.UseCases.DeploymentReviews.GetLatest;

namespace AVAIntegrationModeler.API.DeploymentReviews;

/// <summary>
/// Vrátí poslední kolo zhodnocení nasazení (404, pokud nasazení neexistuje nebo nemá zhodnocení).
/// </summary>
public class GetLatestDeploymentReviewEndpoint(IMediator mediator)
  : Endpoint<DeploymentReviewsRequest, DeploymentReviewDTO>
{
  /// <inheritdoc/>
  public override void Configure()
  {
    Get(DeploymentReviewsRequest.LatestRoute);
    AllowAnonymous();
    Summary(s => s.Summary = "Vrátí poslední kolo zhodnocení nasazení.");
  }

  /// <inheritdoc/>
  public override async Task HandleAsync(DeploymentReviewsRequest request, CancellationToken cancellationToken)
  {
    var result = await mediator.Send(new GetLatestDeploymentReviewQuery(request.DeploymentCode), cancellationToken);
    await DeploymentReviewResponses.SendAsync(this, result, cancellationToken);
  }
}

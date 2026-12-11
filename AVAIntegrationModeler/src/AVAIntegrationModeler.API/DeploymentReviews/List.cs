using AVAIntegrationModeler.Contracts.DeploymentReviews;
using AVAIntegrationModeler.UseCases.DeploymentReviews.List;

namespace AVAIntegrationModeler.API.DeploymentReviews;

/// <summary>
/// Vrátí všechna kola zhodnocení nasazení (od nejnovějšího).
/// </summary>
public class ListDeploymentReviewsEndpoint(IMediator mediator)
  : Endpoint<DeploymentReviewsRequest, DeploymentReviewListResponse>
{
  /// <inheritdoc/>
  public override void Configure()
  {
    Get(DeploymentReviewsRequest.ListRoute);
    AllowAnonymous();
    Summary(s => s.Summary = "Vrátí všechna kola zhodnocení nasazení (od nejnovějšího).");
  }

  /// <inheritdoc/>
  public override async Task HandleAsync(DeploymentReviewsRequest request, CancellationToken cancellationToken)
  {
    var result = await mediator.Send(new ListDeploymentReviewsQuery(request.DeploymentCode), cancellationToken);
    if (result.Status == ResultStatus.NotFound)
    {
      await SendNotFoundAsync(cancellationToken);
      return;
    }
    await SendOkAsync(new DeploymentReviewListResponse { Reviews = result.Value }, cancellationToken);
  }
}

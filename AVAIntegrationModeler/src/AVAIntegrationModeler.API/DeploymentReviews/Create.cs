using AVAIntegrationModeler.Contracts.DeploymentReviews;
using AVAIntegrationModeler.UseCases.DeploymentReviews.Create;

namespace AVAIntegrationModeler.API.DeploymentReviews;

/// <summary>
/// Založí nové kolo zhodnocení nasazení (zapisuje programátor / Claude po kontrole exportu).
/// </summary>
public class CreateDeploymentReviewEndpoint(IMediator mediator)
  : Endpoint<CreateDeploymentReviewRequest, DeploymentReviewDTO>
{
  /// <inheritdoc/>
  public override void Configure()
  {
    Post(CreateDeploymentReviewRequest.Route);
    AllowAnonymous();
    Summary(s => s.Summary = "Založí nové kolo zhodnocení nasazení s nálezy. Otevřené nálezy předchozího kola, které se už nevyskytují, se automaticky vyřeší a zamítnuté se převezmou.");
  }

  /// <inheritdoc/>
  public override async Task HandleAsync(CreateDeploymentReviewRequest request, CancellationToken cancellationToken)
  {
    var result = await mediator.Send(new CreateDeploymentReviewCommand(request.DeploymentCode, request.Review), cancellationToken);
    await DeploymentReviewResponses.SendAsync(this, result, cancellationToken);
  }
}

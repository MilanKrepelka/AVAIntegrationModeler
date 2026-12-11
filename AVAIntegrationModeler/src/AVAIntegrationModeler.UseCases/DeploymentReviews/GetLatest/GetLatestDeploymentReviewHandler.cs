using AVAIntegrationModeler.Contracts.DeploymentReviews;
using AVAIntegrationModeler.Domain.DeploymentAggregate.Specifications;
using AVAIntegrationModeler.Domain.DeploymentReviewAggregate;
using AVAIntegrationModeler.Domain.DeploymentReviewAggregate.Specifications;
using AVAIntegrationModeler.UseCases.DeploymentReviews.Mapping;
using AVAIntegrationModeler.UseCases.Deployments;

namespace AVAIntegrationModeler.UseCases.DeploymentReviews.GetLatest;

/// <summary>
/// Handler dotazu <see cref="GetLatestDeploymentReviewQuery"/>. Vrací NotFound, pokud nasazení neexistuje
/// nebo zatím nemá žádné zhodnocení.
/// </summary>
public class GetLatestDeploymentReviewHandler(
  IDeploymentRepository deploymentRepository,
  IReadRepository<DeploymentReview> reviewRepository
) : IQueryHandler<GetLatestDeploymentReviewQuery, Result<DeploymentReviewDTO>>
{
  /// <inheritdoc/>
  public async Task<Result<DeploymentReviewDTO>> Handle(GetLatestDeploymentReviewQuery request, CancellationToken cancellationToken)
  {
    if (string.IsNullOrWhiteSpace(request.DeploymentCode))
      return Result<DeploymentReviewDTO>.NotFound();

    var deployment = await deploymentRepository.FirstOrDefaultAsync(
      new DeploymentByCodeSpec(request.DeploymentCode), cancellationToken);
    if (deployment is null)
      return Result<DeploymentReviewDTO>.NotFound();

    var review = await reviewRepository.FirstOrDefaultAsync(
      new LatestDeploymentReviewSpec(deployment.Id), cancellationToken);
    if (review is null)
      return Result<DeploymentReviewDTO>.NotFound();

    return Result<DeploymentReviewDTO>.Success(DeploymentReviewMapper.MapToDTO(review)!);
  }
}

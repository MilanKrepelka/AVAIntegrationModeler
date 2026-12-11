using AVAIntegrationModeler.Contracts.DeploymentReviews;
using AVAIntegrationModeler.Domain.DeploymentAggregate.Specifications;
using AVAIntegrationModeler.Domain.DeploymentReviewAggregate;
using AVAIntegrationModeler.Domain.DeploymentReviewAggregate.Specifications;
using AVAIntegrationModeler.UseCases.DeploymentReviews.Mapping;
using AVAIntegrationModeler.UseCases.Deployments;

namespace AVAIntegrationModeler.UseCases.DeploymentReviews.List;

/// <summary>
/// Handler dotazu <see cref="ListDeploymentReviewsQuery"/>.
/// </summary>
public class ListDeploymentReviewsHandler(
  IDeploymentRepository deploymentRepository,
  IReadRepository<DeploymentReview> reviewRepository
) : IQueryHandler<ListDeploymentReviewsQuery, Result<List<DeploymentReviewDTO>>>
{
  /// <inheritdoc/>
  public async Task<Result<List<DeploymentReviewDTO>>> Handle(ListDeploymentReviewsQuery request, CancellationToken cancellationToken)
  {
    if (string.IsNullOrWhiteSpace(request.DeploymentCode))
      return Result<List<DeploymentReviewDTO>>.NotFound();

    var deployment = await deploymentRepository.FirstOrDefaultAsync(
      new DeploymentByCodeSpec(request.DeploymentCode), cancellationToken);
    if (deployment is null)
      return Result<List<DeploymentReviewDTO>>.NotFound();

    var reviews = await reviewRepository.ListAsync(
      new DeploymentReviewsByDeploymentSpec(deployment.Id), cancellationToken);

    return Result<List<DeploymentReviewDTO>>.Success(
      reviews.OrderByDescending(r => r.Round).Select(r => DeploymentReviewMapper.MapToDTO(r)!).ToList());
  }
}

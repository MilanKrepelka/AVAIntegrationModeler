using AVAIntegrationModeler.Contracts;
using AVAIntegrationModeler.Contracts.DeploymentReviews;
using AVAIntegrationModeler.Domain.DeploymentAggregate.Specifications;
using AVAIntegrationModeler.Domain.DeploymentReviewAggregate;
using AVAIntegrationModeler.Domain.DeploymentReviewAggregate.Specifications;
using AVAIntegrationModeler.UseCases.DeploymentReviews.Mapping;
using AVAIntegrationModeler.UseCases.Deployments;

namespace AVAIntegrationModeler.UseCases.DeploymentReviews.UpdateFinding;

/// <summary>
/// Handler příkazu <see cref="UpdateDeploymentReviewFindingCommand"/>.
/// </summary>
public class UpdateDeploymentReviewFindingHandler(
  IDeploymentRepository deploymentRepository,
  IRepository<DeploymentReview> reviewRepository,
  IDeploymentsQueryService deploymentsQueryService,
  TimeProvider timeProvider
) : ICommandHandler<UpdateDeploymentReviewFindingCommand, Result<DeploymentReviewFindingDTO>>
{
  /// <inheritdoc/>
  public async Task<Result<DeploymentReviewFindingDTO>> Handle(UpdateDeploymentReviewFindingCommand request, CancellationToken cancellationToken)
  {
    if (!Enum.IsDefined(request.Status))
      return Result<DeploymentReviewFindingDTO>.Invalid(new ValidationError
      {
        Identifier = nameof(request.Status),
        ErrorMessage = "Neplatný stav nálezu."
      });

    if (string.IsNullOrWhiteSpace(request.DeploymentCode))
      return Result<DeploymentReviewFindingDTO>.NotFound();

    var deployment = await deploymentRepository.FirstOrDefaultAsync(
      new DeploymentByCodeSpec(request.DeploymentCode), cancellationToken);
    if (deployment is null)
      return Result<DeploymentReviewFindingDTO>.NotFound();

    var review = await reviewRepository.FirstOrDefaultAsync(
      new DeploymentReviewByIdSpec(deployment.Id, request.ReviewId), cancellationToken);
    if (review is null)
      return Result<DeploymentReviewFindingDTO>.NotFound();

    var now = timeProvider.GetUtcNow().UtcDateTime;
    if (!review.ChangeFindingStatus(request.FindingId, request.Status, request.ResolutionNote, now))
      return Result<DeploymentReviewFindingDTO>.NotFound();

    await reviewRepository.UpdateAsync(review, cancellationToken);
    deploymentsQueryService.InvalidateCache(Datasource.Database);

    var finding = review.Findings.First(f => f.Id == request.FindingId);
    return Result<DeploymentReviewFindingDTO>.Success(DeploymentReviewMapper.MapToDTO(finding));
  }
}

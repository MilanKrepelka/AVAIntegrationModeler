using AVAIntegrationModeler.Contracts.DeploymentReviews;

namespace AVAIntegrationModeler.UseCases.DeploymentReviews.GetLatest;

/// <summary>
/// Dotaz: poslední kolo zhodnocení nasazení.
/// </summary>
/// <param name="DeploymentCode">Kód nasazení.</param>
public record GetLatestDeploymentReviewQuery(string DeploymentCode)
  : Ardalis.SharedKernel.IQuery<Result<DeploymentReviewDTO>>;

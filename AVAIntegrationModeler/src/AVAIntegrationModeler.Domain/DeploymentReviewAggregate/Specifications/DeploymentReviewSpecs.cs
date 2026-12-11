namespace AVAIntegrationModeler.Domain.DeploymentReviewAggregate.Specifications;

/// <summary>
/// Specifikace: všechna zhodnocení nasazení včetně nálezů, seřazená od nejnovějšího kola.
/// </summary>
public sealed class DeploymentReviewsByDeploymentSpec : Specification<DeploymentReview>
{
  /// <summary>
  /// Vytvoří specifikaci.
  /// </summary>
  /// <param name="deploymentId">Identifikátor nasazení.</param>
  public DeploymentReviewsByDeploymentSpec(Guid deploymentId)
  {
    Query
      .Where(r => r.DeploymentId == deploymentId)
      .Include(r => r.Findings)
      .OrderByDescending(r => r.Round);
  }
}

/// <summary>
/// Specifikace: poslední (nejnovější) zhodnocení nasazení včetně nálezů.
/// </summary>
public sealed class LatestDeploymentReviewSpec : Specification<DeploymentReview>, ISingleResultSpecification<DeploymentReview>
{
  /// <summary>
  /// Vytvoří specifikaci.
  /// </summary>
  /// <param name="deploymentId">Identifikátor nasazení.</param>
  public LatestDeploymentReviewSpec(Guid deploymentId)
  {
    Query
      .Where(r => r.DeploymentId == deploymentId)
      .Include(r => r.Findings)
      .OrderByDescending(r => r.Round)
      .Take(1);
  }
}

/// <summary>
/// Specifikace: zhodnocení podle identifikátoru a nasazení včetně nálezů.
/// </summary>
public sealed class DeploymentReviewByIdSpec : Specification<DeploymentReview>, ISingleResultSpecification<DeploymentReview>
{
  /// <summary>
  /// Vytvoří specifikaci.
  /// </summary>
  /// <param name="deploymentId">Identifikátor nasazení.</param>
  /// <param name="reviewId">Identifikátor zhodnocení.</param>
  public DeploymentReviewByIdSpec(Guid deploymentId, Guid reviewId)
  {
    Query
      .Where(r => r.DeploymentId == deploymentId && r.Id == reviewId)
      .Include(r => r.Findings);
  }
}

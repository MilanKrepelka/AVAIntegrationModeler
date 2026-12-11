using AVAIntegrationModeler.Contracts.DeploymentReviews;

namespace AVAIntegrationModeler.UseCases.DeploymentReviews.List;

/// <summary>
/// Dotaz: všechna kola zhodnocení nasazení (od nejnovějšího).
/// </summary>
/// <param name="DeploymentCode">Kód nasazení.</param>
public record ListDeploymentReviewsQuery(string DeploymentCode)
  : Ardalis.SharedKernel.IQuery<Result<List<DeploymentReviewDTO>>>;

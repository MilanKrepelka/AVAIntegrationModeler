using AVAIntegrationModeler.Contracts.DeploymentReviews;

namespace AVAIntegrationModeler.UseCases.DeploymentReviews.Create;

/// <summary>
/// Příkaz: založí nové kolo zhodnocení nasazení.
/// </summary>
/// <param name="DeploymentCode">Kód nasazení.</param>
/// <param name="Review">Zhodnocení s nálezy (Round, DeploymentId a CreatedAtUtc doplní server).</param>
public record CreateDeploymentReviewCommand(string DeploymentCode, DeploymentReviewDTO Review)
  : Ardalis.SharedKernel.ICommand<Result<DeploymentReviewDTO>>;

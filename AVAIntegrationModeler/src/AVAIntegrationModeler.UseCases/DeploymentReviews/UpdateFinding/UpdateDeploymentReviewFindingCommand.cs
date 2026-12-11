using AVAIntegrationModeler.Contracts.DeploymentReviews;

namespace AVAIntegrationModeler.UseCases.DeploymentReviews.UpdateFinding;

/// <summary>
/// Příkaz: změní stav nálezu zhodnocení (analytik označí nález jako vyřešený, zamítnutý nebo znovu otevřený).
/// </summary>
/// <param name="DeploymentCode">Kód nasazení.</param>
/// <param name="ReviewId">Identifikátor zhodnocení.</param>
/// <param name="FindingId">Identifikátor nálezu.</param>
/// <param name="Status">Nový stav.</param>
/// <param name="ResolutionNote">Poznámka (volitelná).</param>
public record UpdateDeploymentReviewFindingCommand(
  string DeploymentCode,
  Guid ReviewId,
  Guid FindingId,
  ReviewFindingStatus Status,
  string? ResolutionNote) : Ardalis.SharedKernel.ICommand<Result<DeploymentReviewFindingDTO>>;

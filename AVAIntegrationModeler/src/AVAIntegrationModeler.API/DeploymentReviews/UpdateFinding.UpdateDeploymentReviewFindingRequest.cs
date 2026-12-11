namespace AVAIntegrationModeler.API.DeploymentReviews;

/// <summary>
/// Request pro změnu stavu nálezu zhodnocení.
/// </summary>
public class UpdateDeploymentReviewFindingRequest
{
  /// <summary>Route endpointu.</summary>
  public const string Route = "/Deployments/{DeploymentCode}/reviews/{ReviewId}/findings/{FindingId}";

  /// <summary>Kód nasazení (z route).</summary>
  public string DeploymentCode { get; set; } = string.Empty;

  /// <summary>Identifikátor zhodnocení (z route).</summary>
  public Guid ReviewId { get; set; }

  /// <summary>Identifikátor nálezu (z route).</summary>
  public Guid FindingId { get; set; }

  /// <summary>Nový stav nálezu.</summary>
  public Contracts.DeploymentReviews.ReviewFindingStatus Status { get; set; }

  /// <summary>Poznámka k vyřešení nebo zamítnutí.</summary>
  public string? ResolutionNote { get; set; }
}

using AVAIntegrationModeler.Contracts.DeploymentReviews;

namespace AVAIntegrationModeler.API.DeploymentReviews;

/// <summary>
/// Request pro založení nového kola zhodnocení nasazení.
/// </summary>
public class CreateDeploymentReviewRequest
{
  /// <summary>Route endpointu.</summary>
  public const string Route = "/Deployments/{DeploymentCode}/reviews";

  /// <summary>Kód nasazení (z route).</summary>
  public string DeploymentCode { get; set; } = string.Empty;

  /// <summary>Zhodnocení s nálezy.</summary>
  public DeploymentReviewDTO Review { get; set; } = new();
}

namespace AVAIntegrationModeler.API.DeploymentReviews;

/// <summary>
/// Request pro čtení zhodnocení nasazení.
/// </summary>
public class DeploymentReviewsRequest
{
  /// <summary>Route seznamu všech kol.</summary>
  public const string ListRoute = "/Deployments/{DeploymentCode}/reviews";

  /// <summary>Route posledního kola.</summary>
  public const string LatestRoute = "/Deployments/{DeploymentCode}/reviews/latest";

  /// <summary>Kód nasazení (z route).</summary>
  public string DeploymentCode { get; set; } = string.Empty;
}

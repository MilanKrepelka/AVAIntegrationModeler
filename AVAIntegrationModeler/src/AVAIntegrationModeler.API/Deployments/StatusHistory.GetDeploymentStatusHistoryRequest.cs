namespace AVAIntegrationModeler.API.Deployments;

/// <summary>
/// Request pro historii stavů nasazení.
/// </summary>
public class GetDeploymentStatusHistoryRequest
{
  /// <summary>Route endpointu.</summary>
  public const string Route = "/Deployments/{DeploymentCode}/status-history";

  /// <summary>Kód nasazení (z route).</summary>
  public string DeploymentCode { get; set; } = string.Empty;
}

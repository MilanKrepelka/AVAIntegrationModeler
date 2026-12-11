using AVAIntegrationModeler.Contracts.Deployments;

namespace AVAIntegrationModeler.API.Deployments;

/// <summary>
/// Request pro ruční změnu stavu nasazení.
/// </summary>
public class ChangeDeploymentStatusRequest
{
  /// <summary>Route endpointu.</summary>
  public const string Route = "/Deployments/{DeploymentCode}/status";

  /// <summary>Kód nasazení (z route).</summary>
  public string DeploymentCode { get; set; } = string.Empty;

  /// <summary>Nový stav.</summary>
  public DeploymentStatus Status { get; set; }

  /// <summary>Poznámka (volitelná).</summary>
  public string? Note { get; set; }

  /// <summary>Kdo stav mění (volitelné, výchozí „Modeler“).</summary>
  public string? ChangedBy { get; set; }
}

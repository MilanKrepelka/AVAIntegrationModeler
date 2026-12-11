using AVAIntegrationModeler.Contracts.Deployments;

namespace AVAIntegrationModeler.Web.SyncfusionApp.ViewModels;

/// <summary>
/// Texty, barvy a role pro zobrazení stavu nasazení v UI.
/// </summary>
public static class DeploymentStatusDisplay
{
  /// <summary>Pořadí stavů pro výběr v UI (podle postupu vývoje).</summary>
  public static readonly IReadOnlyList<DeploymentStatus> Ordered =
  [
    DeploymentStatus.HandedOver,
    DeploymentStatus.ChangesRequested,
    DeploymentStatus.DocumentationReview,
    DeploymentStatus.ApprovedByAnalyst,
    DeploymentStatus.WithArchitect,
    DeploymentStatus.Deployed,
    DeploymentStatus.Cancelled
  ];

  /// <summary>Český název stavu.</summary>
  public static string StatusText(DeploymentStatus status) => status switch
  {
    DeploymentStatus.HandedOver => "Předáno ke kontrole",
    DeploymentStatus.ChangesRequested => "K opravě",
    DeploymentStatus.DocumentationReview => "Dokumentace ke schválení",
    DeploymentStatus.ApprovedByAnalyst => "Schváleno analytikem",
    DeploymentStatus.WithArchitect => "U architekta",
    DeploymentStatus.Deployed => "Nasazeno",
    DeploymentStatus.Cancelled => "Zrušeno",
    _ => status.ToString()
  };

  /// <summary>Kdo je ve stavu na tahu (null = nikdo, stav je konečný).</summary>
  public static string? WaitingOn(DeploymentStatus status) => status switch
  {
    DeploymentStatus.HandedOver => "programátor",
    DeploymentStatus.ChangesRequested => "analytik",
    DeploymentStatus.DocumentationReview => "analytik",
    DeploymentStatus.ApprovedByAnalyst => "programátor",
    DeploymentStatus.WithArchitect => "architekt",
    _ => null
  };

  /// <summary>Text stavu včetně role na tahu, např. „K opravě – čeká na: analytik“.</summary>
  public static string StatusWithRoleText(DeploymentStatus status)
    => WaitingOn(status) is { } role ? $"{StatusText(status)} – čeká na: {role}" : StatusText(status);

  /// <summary>Bootstrap třída odznaku stavu.</summary>
  public static string BadgeCss(DeploymentStatus status) => status switch
  {
    DeploymentStatus.HandedOver => "bg-primary",
    DeploymentStatus.ChangesRequested => "bg-danger",
    DeploymentStatus.DocumentationReview => "bg-warning text-dark",
    DeploymentStatus.ApprovedByAnalyst => "bg-info text-dark",
    DeploymentStatus.WithArchitect => "bg-dark",
    DeploymentStatus.Deployed => "bg-success",
    _ => "bg-secondary"
  };
}

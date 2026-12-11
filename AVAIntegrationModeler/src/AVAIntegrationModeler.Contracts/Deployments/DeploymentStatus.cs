namespace AVAIntegrationModeler.Contracts.Deployments;

/// <summary>
/// Stav nasazení v postupu vývoje (analytik → programátor → architekt).
/// </summary>
public enum DeploymentStatus
{
  /// <summary>Předáno ke kontrole – na tahu je programátor (export, AI kontrola). Výchozí stav nového nasazení.</summary>
  HandedOver = 0,

  /// <summary>K opravě – na tahu je analytik (nálezy AI kontroly nebo připomínky k dokumentaci).</summary>
  ChangesRequested = 1,

  /// <summary>Dokumentace ke schválení – modely jsou v AVAPlace alpha, dokumentace v draftu, na tahu je analytik.</summary>
  DocumentationReview = 2,

  /// <summary>Schváleno analytikem – na tahu je programátor (skripty, PR pro architekta).</summary>
  ApprovedByAnalyst = 3,

  /// <summary>U architekta – PR jsou založené, na tahu je architekt.</summary>
  WithArchitect = 4,

  /// <summary>Nasazeno do produkční stage (nastavuje se ručně).</summary>
  Deployed = 5,

  /// <summary>Zrušeno – nasazení se nebude dělat.</summary>
  Cancelled = 6
}

/// <summary>
/// Záznam o změně stavu nasazení.
/// </summary>
public record DeploymentStatusChangeDTO
{
  /// <summary>Identifikátor záznamu.</summary>
  public Guid Id { get; init; }

  /// <summary>Identifikátor nasazení.</summary>
  public Guid DeploymentId { get; init; }

  /// <summary>Původní stav.</summary>
  public DeploymentStatus FromStatus { get; init; }

  /// <summary>Nový stav.</summary>
  public DeploymentStatus ToStatus { get; init; }

  /// <summary>Okamžik změny (UTC).</summary>
  public DateTime ChangedAtUtc { get; init; }

  /// <summary>Kdo stav změnil (např. „Claude“, „Modeler“).</summary>
  public string ChangedBy { get; init; } = string.Empty;

  /// <summary>Poznámka ke změně.</summary>
  public string? Note { get; init; }

  /// <summary>True = změna provedená automaticky (zhodnocení, upload, ukončení vývoje); false = ruční změna.</summary>
  public bool IsAutomatic { get; init; }
}

/// <summary>
/// Odpověď s historií změn stavu nasazení (od nejnovější).
/// </summary>
public class DeploymentStatusHistoryResponse
{
  /// <summary>Změny stavu.</summary>
  public List<DeploymentStatusChangeDTO> Changes { get; set; } = [];
}

/// <summary>
/// Požadavek na ruční změnu stavu nasazení.
/// </summary>
public record ChangeDeploymentStatusDTO
{
  /// <summary>Nový stav.</summary>
  public DeploymentStatus Status { get; init; }

  /// <summary>Poznámka (volitelná).</summary>
  public string? Note { get; init; }

  /// <summary>Kdo stav mění (volitelné, výchozí „Modeler“).</summary>
  public string? ChangedBy { get; init; }
}

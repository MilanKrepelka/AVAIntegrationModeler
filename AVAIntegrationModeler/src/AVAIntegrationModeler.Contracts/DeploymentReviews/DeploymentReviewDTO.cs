namespace AVAIntegrationModeler.Contracts.DeploymentReviews;

/// <summary>
/// Zhodnocení nasazení – výsledek jednoho kola kontroly modelů a unified data podle kontrolního seznamu VDM.
/// </summary>
public record DeploymentReviewDTO
{
  /// <summary>Identifikátor zhodnocení (při vytváření může být prázdný).</summary>
  public Guid Id { get; init; }

  /// <summary>Identifikátor nasazení, ke kterému zhodnocení patří (vyplňuje server).</summary>
  public Guid DeploymentId { get; init; }

  /// <summary>Pořadové číslo kola (1, 2, …) – vyplňuje server.</summary>
  public int Round { get; init; }

  /// <summary>Okamžik vytvoření zhodnocení v UTC – vyplňuje server.</summary>
  public DateTime CreatedAtUtc { get; init; }

  /// <summary>Autor zhodnocení (např. „Claude“).</summary>
  public string Author { get; init; } = string.Empty;

  /// <summary>Verdikt zhodnocení.</summary>
  public ReviewVerdict Verdict { get; init; }

  /// <summary>Souhrn zhodnocení (markdown).</summary>
  public string? Summary { get; init; }

  /// <summary>Nálezy zhodnocení.</summary>
  public List<DeploymentReviewFindingDTO> Findings { get; init; } = [];
}

/// <summary>
/// Jeden nález zhodnocení nasazení.
/// </summary>
public record DeploymentReviewFindingDTO
{
  /// <summary>Identifikátor nálezu (při vytváření může být prázdný).</summary>
  public Guid Id { get; init; }

  /// <summary>Kód pravidla z kontrolního seznamu VDM (např. „D2a“).</summary>
  public string RuleCode { get; init; } = string.Empty;

  /// <summary>Závažnost nálezu.</summary>
  public ReviewFindingSeverity Severity { get; init; }

  /// <summary>Kód dotčeného datového modelu (prázdný u nálezů celého nasazení).</summary>
  public string? ModelCode { get; init; }

  /// <summary>Identifikátor dotčeného datového modelu (volitelný, pro odkaz do editace).</summary>
  public Guid? ModelId { get; init; }

  /// <summary>Název dotčeného pole nebo hodnoty unified data (volitelný).</summary>
  public string? FieldName { get; init; }

  /// <summary>Popis problému.</summary>
  public string Message { get; init; } = string.Empty;

  /// <summary>Návrh opravy (volitelný).</summary>
  public string? Suggestion { get; init; }

  /// <summary>Stav nálezu.</summary>
  public ReviewFindingStatus Status { get; init; }

  /// <summary>Poznámka k vyřešení nebo zamítnutí.</summary>
  public string? ResolutionNote { get; init; }

  /// <summary>Okamžik poslední změny stavu v UTC.</summary>
  public DateTime? StatusChangedAtUtc { get; init; }
}

/// <summary>
/// Odpověď se seznamem zhodnocení nasazení (seřazeno od nejnovějšího kola).
/// </summary>
public class DeploymentReviewListResponse
{
  /// <summary>Zhodnocení nasazení.</summary>
  public List<DeploymentReviewDTO> Reviews { get; set; } = [];
}

/// <summary>
/// Požadovaná změna stavu nálezu.
/// </summary>
public record UpdateDeploymentReviewFindingDTO
{
  /// <summary>Nový stav nálezu.</summary>
  public ReviewFindingStatus Status { get; init; }

  /// <summary>Poznámka k vyřešení nebo zamítnutí (volitelná).</summary>
  public string? ResolutionNote { get; init; }
}

namespace AVAIntegrationModeler.Contracts.DTO;

/// <summary>
/// DTO pro nasazení (Deployment).
/// </summary>
public record DeploymentDTO
{
  /// <summary>
  /// Jedinečný identifikátor nasazení.
  /// </summary>
  public Guid Id { get; init; }

  /// <summary>
  /// Kód nasazení pro jednoznačnou identifikaci.
  /// </summary>
  public string Code { get; init; } = string.Empty;

  /// <summary>
  /// Název nasazení.
  /// </summary>
  public string Name { get; init; } = string.Empty;

  /// <summary>
  /// URL odkaz na ticket nasazení (volitelné).
  /// </summary>
  public string? Ticket { get; init; }

  /// <summary>
  /// Popis nasazení (volitelné).
  /// </summary>
  public string? Description { get; init; }

  /// <summary>
  /// Identifikátory datových modelů zahrnutých v nasazení.
  /// </summary>
  public List<Guid> DataModelIds { get; init; } = new();

  /// <summary>
  /// Datum a čas posledního uložení nasazení (UTC).
  /// </summary>
  public DateTime? LastSaveDateTime { get; init; }

  /// <summary>
  /// Datum a čas posledního nasazení do AVAPlace (UTC).
  /// </summary>
  public DateTime? LastDeploymentDateTime { get; init; }

  /// <summary>
  /// Stav nasazení. Jen pro čtení – mění se přes PUT /Deployments/{code}/status, Create/Update ho ignorují.
  /// </summary>
  public Deployments.DeploymentStatus Status { get; init; }

  /// <summary>
  /// Okamžik poslední změny stavu (UTC). Jen pro čtení.
  /// </summary>
  public DateTime? StatusChangedAtUtc { get; init; }

  /// <summary>
  /// Verdikt posledního zhodnocení nasazení (null = nasazení zatím nebylo zhodnoceno). Jen pro čtení – vyplňuje server.
  /// </summary>
  public DeploymentReviews.ReviewVerdict? LatestReviewVerdict { get; init; }

  /// <summary>
  /// Číslo kola posledního zhodnocení (null = bez zhodnocení). Jen pro čtení – vyplňuje server.
  /// </summary>
  public int? LatestReviewRound { get; init; }

  /// <summary>
  /// Okamžik posledního zhodnocení v UTC (null = bez zhodnocení). Jen pro čtení – vyplňuje server.
  /// </summary>
  public DateTime? LatestReviewAtUtc { get; init; }

  /// <summary>
  /// Počet otevřených nálezů posledního zhodnocení (null = bez zhodnocení). Jen pro čtení – vyplňuje server.
  /// </summary>
  public int? LatestReviewOpenFindings { get; init; }
}

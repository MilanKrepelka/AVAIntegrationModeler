namespace AVAIntegrationModeler.Web.SyncfusionApp.ViewModels.List;

/// <summary>
/// ViewModel pro zobrazení nasazení v seznamu.
/// </summary>
public class DeploymentListViewModel
{
  /// <summary>
  /// Jedinečný identifikátor nasazení.
  /// </summary>
  public Guid Id { get; init; }

  /// <summary>
  /// Kód nasazení.
  /// </summary>
  public string Code { get; init; } = string.Empty;

  /// <summary>
  /// Název nasazení.
  /// </summary>
  public string Name { get; init; } = string.Empty;

  /// <summary>
  /// Počet datových modelů v nasazení.
  /// </summary>
  public int DataModelCount { get; init; }

  /// <summary>
  /// Datum a čas posledního uložení nasazení (UTC).
  /// </summary>
  public DateTime? LastSaveDateTime { get; init; }

  /// <summary>
  /// Datum a čas posledního nasazení do AVAPlace (UTC).
  /// </summary>
  public DateTime? LastDeploymentDateTime { get; init; }

  /// <summary>
  /// Textová reprezentace ID pro vyhledávání v gridu.
  /// </summary>
  public string IdText => Id.ToString();

  /// <summary>Verdikt posledního zhodnocení (null = nezhodnoceno).</summary>
  public Contracts.DeploymentReviews.ReviewVerdict? LatestReviewVerdict { get; init; }

  /// <summary>Počet otevřených nálezů posledního zhodnocení.</summary>
  public int? LatestReviewOpenFindings { get; init; }

  /// <summary>Číslo kola posledního zhodnocení.</summary>
  public int? LatestReviewRound { get; init; }

  /// <summary>Okamžik posledního zhodnocení (UTC).</summary>
  public DateTime? LatestReviewAtUtc { get; init; }

  /// <summary>Souhrnný text zhodnocení pro sloupec gridu (filtrovatelný a řaditelný).</summary>
  public string ReviewText => DeploymentReviewDisplay.SummaryText(LatestReviewVerdict, LatestReviewOpenFindings, LatestReviewRound);
}

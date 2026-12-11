using AVAIntegrationModeler.Contracts.DeploymentReviews;

namespace AVAIntegrationModeler.Web.SyncfusionApp.ViewModels;

/// <summary>
/// Texty a barvy pro zobrazení zhodnocení nasazení v UI (sdílené přehledem nasazení i detailem).
/// </summary>
public static class DeploymentReviewDisplay
{
  /// <summary>Text pro nasazení bez zhodnocení.</summary>
  public const string NotReviewedText = "Nezhodnoceno";

  /// <summary>Český text verdiktu.</summary>
  public static string VerdictText(ReviewVerdict verdict) => verdict switch
  {
    ReviewVerdict.Approved => "Schváleno",
    ReviewVerdict.ChangesRequested => "K opravě",
    _ => verdict.ToString()
  };

  /// <summary>Bootstrap třída odznaku verdiktu (null = nezhodnoceno).</summary>
  public static string VerdictBadgeCss(ReviewVerdict? verdict) => verdict switch
  {
    ReviewVerdict.Approved => "bg-success",
    ReviewVerdict.ChangesRequested => "bg-danger",
    _ => "bg-secondary"
  };

  /// <summary>
  /// Souhrnný text posledního zhodnocení pro přehled nasazení, např. „K opravě · 3 otevřené (kolo 2)“.
  /// </summary>
  public static string SummaryText(ReviewVerdict? verdict, int? openFindings, int? round)
  {
    if (verdict is null)
      return NotReviewedText;
    var text = VerdictText(verdict.Value);
    if (openFindings is > 0)
      text += $" · {openFindings} {OpenFindingsWord(openFindings.Value)}";
    if (round is not null)
      text += $" (kolo {round})";
    return text;
  }

  /// <summary>Správný tvar slova „otevřený“ podle počtu.</summary>
  public static string OpenFindingsWord(int count) => count switch
  {
    1 => "otevřený",
    >= 2 and <= 4 => "otevřené",
    _ => "otevřených"
  };

  /// <summary>Český text závažnosti.</summary>
  public static string SeverityText(ReviewFindingSeverity severity) => severity switch
  {
    ReviewFindingSeverity.Error => "Chyba",
    ReviewFindingSeverity.Warning => "Varování",
    ReviewFindingSeverity.Process => "Proces",
    ReviewFindingSeverity.Info => "Info",
    _ => severity.ToString()
  };

  /// <summary>Bootstrap třída odznaku závažnosti.</summary>
  public static string SeverityBadgeCss(ReviewFindingSeverity severity) => severity switch
  {
    ReviewFindingSeverity.Error => "bg-danger",
    ReviewFindingSeverity.Warning => "bg-warning text-dark",
    ReviewFindingSeverity.Process => "bg-info text-dark",
    _ => "bg-secondary"
  };

  /// <summary>Český text stavu nálezu.</summary>
  public static string StatusText(ReviewFindingStatus status) => status switch
  {
    ReviewFindingStatus.Open => "Otevřený",
    ReviewFindingStatus.Resolved => "Vyřešený",
    ReviewFindingStatus.Dismissed => "Zamítnutý",
    _ => status.ToString()
  };

  /// <summary>Bootstrap třída odznaku stavu nálezu.</summary>
  public static string StatusBadgeCss(ReviewFindingStatus status) => status switch
  {
    ReviewFindingStatus.Open => "bg-primary",
    ReviewFindingStatus.Resolved => "bg-success",
    ReviewFindingStatus.Dismissed => "bg-secondary",
    _ => "bg-light text-dark"
  };
}

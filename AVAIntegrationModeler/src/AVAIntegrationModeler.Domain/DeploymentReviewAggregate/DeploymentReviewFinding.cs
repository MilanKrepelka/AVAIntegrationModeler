using AVAIntegrationModeler.Contracts.DeploymentReviews;

namespace AVAIntegrationModeler.Domain.DeploymentReviewAggregate;

/// <summary>
/// Nález zhodnocení nasazení – jeden konkrétní problém v modelu, poli nebo unified data.
/// </summary>
public class DeploymentReviewFinding : DomainEntityBase<Guid>
{
  /// <summary>
  /// Privátní konstruktor pro EF Core.
  /// </summary>
  private DeploymentReviewFinding() { }

  /// <summary>
  /// Vytvoří nový otevřený nález.
  /// </summary>
  /// <param name="id">Identifikátor nálezu (Guid.Empty = vygeneruje se nový).</param>
  /// <param name="reviewId">Identifikátor zhodnocení.</param>
  /// <param name="ruleCode">Kód pravidla z kontrolního seznamu VDM.</param>
  /// <param name="severity">Závažnost.</param>
  /// <param name="message">Popis problému.</param>
  public DeploymentReviewFinding(Guid id, Guid reviewId, string ruleCode, ReviewFindingSeverity severity, string message)
  {
    Id = id == Guid.Empty ? Guid.NewGuid() : id;
    ReviewId = reviewId;
    RuleCode = Guard.Against.NullOrWhiteSpace(ruleCode, nameof(ruleCode)).Trim();
    Severity = severity;
    Message = Guard.Against.NullOrWhiteSpace(message, nameof(message)).Trim();
    Status = ReviewFindingStatus.Open;
  }

  /// <summary>Identifikátor zhodnocení, ke kterému nález patří.</summary>
  public Guid ReviewId { get; private set; }

  /// <summary>Kód pravidla z kontrolního seznamu VDM (např. „D2a“).</summary>
  public string RuleCode { get; private set; } = string.Empty;

  /// <summary>Závažnost nálezu.</summary>
  public ReviewFindingSeverity Severity { get; private set; }

  /// <summary>Kód dotčeného datového modelu.</summary>
  public string? ModelCode { get; private set; }

  /// <summary>Identifikátor dotčeného datového modelu.</summary>
  public Guid? ModelId { get; private set; }

  /// <summary>Název dotčeného pole nebo hodnoty unified data.</summary>
  public string? FieldName { get; private set; }

  /// <summary>Popis problému.</summary>
  public string Message { get; private set; } = string.Empty;

  /// <summary>Návrh opravy.</summary>
  public string? Suggestion { get; private set; }

  /// <summary>Stav nálezu.</summary>
  public ReviewFindingStatus Status { get; private set; }

  /// <summary>Poznámka k vyřešení nebo zamítnutí.</summary>
  public string? ResolutionNote { get; private set; }

  /// <summary>Okamžik poslední změny stavu v UTC.</summary>
  public DateTime? StatusChangedAtUtc { get; private set; }

  /// <summary>
  /// Klíč pro párování stejného nálezu mezi koly (pravidlo + model + pole, bez ohledu na velikost písmen).
  /// </summary>
  public string MatchKey => BuildMatchKey(RuleCode, ModelCode, FieldName);

  /// <summary>
  /// Sestaví klíč pro párování nálezů mezi koly.
  /// </summary>
  public static string BuildMatchKey(string? ruleCode, string? modelCode, string? fieldName)
    => $"{ruleCode?.Trim()}|{modelCode?.Trim()}|{fieldName?.Trim()}".ToLowerInvariant();

  /// <summary>
  /// Nastaví dotčený model.
  /// </summary>
  public DeploymentReviewFinding SetModel(string? modelCode, Guid? modelId)
  {
    ModelCode = string.IsNullOrWhiteSpace(modelCode) ? null : modelCode.Trim();
    ModelId = modelId == Guid.Empty ? null : modelId;
    return this;
  }

  /// <summary>
  /// Nastaví dotčené pole.
  /// </summary>
  public DeploymentReviewFinding SetFieldName(string? fieldName)
  {
    FieldName = string.IsNullOrWhiteSpace(fieldName) ? null : fieldName.Trim();
    return this;
  }

  /// <summary>
  /// Nastaví návrh opravy.
  /// </summary>
  public DeploymentReviewFinding SetSuggestion(string? suggestion)
  {
    Suggestion = string.IsNullOrWhiteSpace(suggestion) ? null : suggestion.Trim();
    return this;
  }

  /// <summary>
  /// Změní stav nálezu.
  /// </summary>
  /// <param name="status">Nový stav.</param>
  /// <param name="note">Poznámka (u návratu do stavu Otevřený se maže).</param>
  /// <param name="changedAtUtc">Okamžik změny (UTC).</param>
  public DeploymentReviewFinding ChangeStatus(ReviewFindingStatus status, string? note, DateTime changedAtUtc)
  {
    Guard.Against.EnumOutOfRange(status, nameof(status));
    Status = status;
    ResolutionNote = status == ReviewFindingStatus.Open || string.IsNullOrWhiteSpace(note) ? null : note.Trim();
    StatusChangedAtUtc = changedAtUtc;
    return this;
  }
}

using AVAIntegrationModeler.Contracts.DeploymentReviews;

namespace AVAIntegrationModeler.Domain.DeploymentReviewAggregate;

/// <summary>
/// Aggregate root pro zhodnocení nasazení – výsledek jednoho kola kontroly nasazení podle kontrolního seznamu VDM.
/// </summary>
public class DeploymentReview : DomainEntityBase<Guid>, IAggregateRoot
{
  private readonly List<DeploymentReviewFinding> _findings = new();

  /// <summary>
  /// Privátní konstruktor pro EF Core.
  /// </summary>
  private DeploymentReview() { }

  /// <summary>
  /// Vytvoří nové zhodnocení nasazení.
  /// </summary>
  /// <param name="id">Identifikátor zhodnocení (Guid.Empty = vygeneruje se nový).</param>
  /// <param name="deploymentId">Identifikátor nasazení.</param>
  /// <param name="round">Pořadové číslo kola (od 1).</param>
  /// <param name="author">Autor zhodnocení.</param>
  /// <param name="verdict">Verdikt.</param>
  /// <param name="createdAtUtc">Okamžik vytvoření (UTC).</param>
  public DeploymentReview(Guid id, Guid deploymentId, int round, string author, ReviewVerdict verdict, DateTime createdAtUtc)
  {
    Id = id == Guid.Empty ? Guid.NewGuid() : id;
    DeploymentId = Guard.Against.Default(deploymentId, nameof(deploymentId));
    Round = Guard.Against.NegativeOrZero(round, nameof(round));
    Author = Guard.Against.NullOrWhiteSpace(author, nameof(author)).Trim();
    Verdict = Guard.Against.EnumOutOfRange(verdict, nameof(verdict));
    CreatedAtUtc = Guard.Against.Default(createdAtUtc, nameof(createdAtUtc));
  }

  /// <summary>Identifikátor nasazení.</summary>
  public Guid DeploymentId { get; private set; }

  /// <summary>Pořadové číslo kola.</summary>
  public int Round { get; private set; }

  /// <summary>Autor zhodnocení.</summary>
  public string Author { get; private set; } = string.Empty;

  /// <summary>Verdikt zhodnocení.</summary>
  public ReviewVerdict Verdict { get; private set; }

  /// <summary>Souhrn zhodnocení (markdown).</summary>
  public string? Summary { get; private set; }

  /// <summary>Okamžik vytvoření zhodnocení (UTC).</summary>
  public DateTime CreatedAtUtc { get; private set; }

  /// <summary>Nálezy zhodnocení.</summary>
  public IReadOnlyCollection<DeploymentReviewFinding> Findings => _findings.AsReadOnly();

  /// <summary>Počet otevřených nálezů.</summary>
  public int OpenFindingsCount => _findings.Count(f => f.Status == ReviewFindingStatus.Open);

  /// <summary>
  /// Nastaví souhrn zhodnocení.
  /// </summary>
  public DeploymentReview SetSummary(string? summary)
  {
    Summary = string.IsNullOrWhiteSpace(summary) ? null : summary.Trim();
    return this;
  }

  /// <summary>
  /// Přidá nový otevřený nález.
  /// </summary>
  /// <returns>Přidaný nález.</returns>
  public DeploymentReviewFinding AddFinding(Guid id, string ruleCode, ReviewFindingSeverity severity, string message)
  {
    var finding = new DeploymentReviewFinding(id, Id, ruleCode, severity, message);
    if (_findings.Any(f => f.Id == finding.Id))
      throw new ArgumentException($"Nález s identifikátorem {finding.Id} už ve zhodnocení existuje.", nameof(id));
    _findings.Add(finding);
    return finding;
  }

  /// <summary>
  /// Změní stav nálezu.
  /// </summary>
  /// <returns>True, pokud nález existuje a stav byl změněn; jinak false.</returns>
  public bool ChangeFindingStatus(Guid findingId, ReviewFindingStatus status, string? note, DateTime changedAtUtc)
  {
    var finding = _findings.FirstOrDefault(f => f.Id == findingId);
    if (finding is null)
      return false;
    finding.ChangeStatus(status, note, changedAtUtc);
    return true;
  }

  /// <summary>
  /// Převezme zamítnutí z předchozího kola: nález, který byl v předchozím kole zamítnut jako záměr,
  /// se v tomto kole rovnou označí jako zamítnutý se stejnou poznámkou.
  /// </summary>
  /// <param name="previous">Zhodnocení předchozího kola.</param>
  /// <param name="changedAtUtc">Okamžik změny (UTC).</param>
  /// <returns>Počet převzatých zamítnutí.</returns>
  public int CarryOverDismissedFrom(DeploymentReview previous, DateTime changedAtUtc)
  {
    Guard.Against.Null(previous, nameof(previous));
    var dismissed = previous.Findings
      .Where(f => f.Status == ReviewFindingStatus.Dismissed)
      .GroupBy(f => f.MatchKey)
      .ToDictionary(g => g.Key, g => g.First());

    var count = 0;
    foreach (var finding in _findings.Where(f => f.Status == ReviewFindingStatus.Open))
    {
      if (!dismissed.TryGetValue(finding.MatchKey, out var source))
        continue;
      var note = $"Zamítnuto v kole {previous.Round}" + (source.ResolutionNote is null ? "." : $": {source.ResolutionNote}");
      finding.ChangeStatus(ReviewFindingStatus.Dismissed, note, changedAtUtc);
      count++;
    }
    return count;
  }

  /// <summary>
  /// Automaticky vyřeší otevřené nálezy tohoto kola, které se v novějším kole už neobjevily.
  /// </summary>
  /// <param name="newer">Zhodnocení novějšího kola.</param>
  /// <param name="changedAtUtc">Okamžik změny (UTC).</param>
  /// <returns>Počet automaticky vyřešených nálezů.</returns>
  public int ResolveFindingsAbsentIn(DeploymentReview newer, DateTime changedAtUtc)
  {
    Guard.Against.Null(newer, nameof(newer));
    var newerKeys = newer.Findings.Select(f => f.MatchKey).ToHashSet();

    var count = 0;
    foreach (var finding in _findings.Where(f => f.Status == ReviewFindingStatus.Open))
    {
      if (newerKeys.Contains(finding.MatchKey))
        continue;
      finding.ChangeStatus(ReviewFindingStatus.Resolved, $"Automaticky vyřešeno – v kole {newer.Round} se už nevyskytuje.", changedAtUtc);
      count++;
    }
    return count;
  }
}

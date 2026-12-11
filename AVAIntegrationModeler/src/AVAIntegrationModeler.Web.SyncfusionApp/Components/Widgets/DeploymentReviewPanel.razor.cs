using AVAIntegrationModeler.API.Client;
using AVAIntegrationModeler.Contracts.DeploymentReviews;
using Microsoft.AspNetCore.Components;

namespace AVAIntegrationModeler.Web.SyncfusionApp.Components.Widgets;

/// <summary>
/// Panel se zhodnocením nasazení: verdikt, souhrn, nálezy a jejich označování analytikem (vyřešeno / zamítnuto / znovu otevřít).
/// </summary>
public partial class DeploymentReviewPanel : ComponentBase, IDisposable
{
  private readonly CancellationTokenSource _cts = new();
  private List<DeploymentReviewDTO> _reviews = new();
  private Guid _selectedReviewId;
  private bool _loading;
  private string? _error;
  private string _statusFilter = "open";
  private string _severityFilter = "all";

  private Guid? _editingFindingId;
  private ReviewFindingStatus _editingStatus;
  private string? _editingNote;
  private bool _saving;
  private string? _actionMessage;
  private bool _actionSuccess;
  private string? _loadedCode;

  /// <summary>Klient API.</summary>
  [Inject] private IAVAIntegrationModelerApiClient ApiClient { get; set; } = default!;

  /// <summary>Kód nasazení.</summary>
  [Parameter, EditorRequired] public string DeploymentCode { get; set; } = string.Empty;

  /// <summary>Volá se s Id modelu, když uživatel klikne na model v nálezu.</summary>
  [Parameter] public EventCallback<Guid> OnEditModel { get; set; }

  /// <summary>Volá se po načtení nebo změně – předá poslední kolo zhodnocení (null = bez zhodnocení).</summary>
  [Parameter] public EventCallback<DeploymentReviewDTO?> OnLatestChanged { get; set; }

  /// <summary>Právě zobrazené kolo.</summary>
  private DeploymentReviewDTO? SelectedReview => _reviews.FirstOrDefault(r => r.Id == _selectedReviewId) ?? _reviews.FirstOrDefault();

  /// <summary>Zda je zobrazené kolo poslední.</summary>
  private bool IsLatest => SelectedReview is not null && SelectedReview.Id == _reviews.FirstOrDefault()?.Id;

  /// <summary>Nálezy zobrazeného kola po aplikaci filtrů.</summary>
  private IEnumerable<DeploymentReviewFindingDTO> FilteredFindings
    => FilterFindings(SelectedReview?.Findings ?? [], _statusFilter, _severityFilter);

  /// <summary>
  /// Vyfiltruje nálezy podle stavu („open“, „all“ nebo název <see cref="ReviewFindingStatus"/>) a závažnosti („all“ nebo název <see cref="ReviewFindingSeverity"/>).
  /// </summary>
  public static IEnumerable<DeploymentReviewFindingDTO> FilterFindings(
    IEnumerable<DeploymentReviewFindingDTO> findings, string statusFilter, string severityFilter)
  {
    var result = findings;
    if (statusFilter == "open")
      result = result.Where(f => f.Status == ReviewFindingStatus.Open);
    else if (Enum.TryParse<ReviewFindingStatus>(statusFilter, out var status))
      result = result.Where(f => f.Status == status);

    if (Enum.TryParse<ReviewFindingSeverity>(severityFilter, out var severity))
      result = result.Where(f => f.Severity == severity);

    return result;
  }

  /// <inheritdoc/>
  protected override async Task OnParametersSetAsync()
  {
    if (string.IsNullOrEmpty(DeploymentCode) || DeploymentCode == _loadedCode)
      return;
    _loadedCode = DeploymentCode;
    await LoadAsync();
  }

  /// <summary>
  /// Načte všechna kola zhodnocení nasazení.
  /// </summary>
  private async Task LoadAsync()
  {
    _loading = true;
    _error = null;
    _actionMessage = null;
    try
    {
      var reviews = await ApiClient.GetDeploymentReviews(DeploymentCode, _cts.Token);
      _reviews = reviews.OrderByDescending(r => r.Round).ToList();
      _selectedReviewId = _reviews.FirstOrDefault()?.Id ?? Guid.Empty;
      await OnLatestChanged.InvokeAsync(_reviews.FirstOrDefault());
    }
    catch (OperationCanceledException) when (_cts.IsCancellationRequested)
    {
      return;
    }
    catch (Exception ex)
    {
      _error = $"Zhodnocení se nepodařilo načíst: {ex.Message}";
    }
    finally
    {
      _loading = false;
    }
  }

  private void OnRoundChanged(ChangeEventArgs e)
  {
    if (Guid.TryParse(e.Value?.ToString(), out var id))
      _selectedReviewId = id;
    CancelStatusChange();
  }

  private void BeginStatusChange(DeploymentReviewFindingDTO finding, ReviewFindingStatus status)
  {
    _editingFindingId = finding.Id;
    _editingStatus = status;
    _editingNote = null;
    _actionMessage = null;
  }

  private void CancelStatusChange()
  {
    _editingFindingId = null;
    _editingNote = null;
  }

  private async Task ConfirmStatusChangeAsync()
  {
    if (_editingFindingId is not { } findingId) return;
    await ChangeStatusAsync(findingId, _editingStatus, _editingNote);
  }

  /// <summary>
  /// Změní stav nálezu přes API a výsledek promítne do zobrazeného kola.
  /// </summary>
  private async Task ChangeStatusAsync(Guid findingId, ReviewFindingStatus status, string? note)
  {
    var review = SelectedReview;
    if (review is null) return;

    _saving = true;
    try
    {
      var result = await ApiClient.UpdateDeploymentReviewFinding(
        DeploymentCode, review.Id, findingId,
        new UpdateDeploymentReviewFindingDTO { Status = status, ResolutionNote = note },
        _cts.Token);

      _actionSuccess = result.IsSuccess;
      if (result.IsSuccess)
      {
        var updated = ReplaceFinding(review, result.Value);
        _reviews = _reviews.Select(r => r.Id == updated.Id ? updated : r).ToList();
        _actionMessage = $"Nález {result.Value.RuleCode} je ve stavu {ViewModels.DeploymentReviewDisplay.StatusText(result.Value.Status)}.";
        CancelStatusChange();
        if (IsLatest)
          await OnLatestChanged.InvokeAsync(updated);
      }
      else
      {
        _actionMessage = result.ValidationErrors.Any()
          ? string.Join(", ", result.ValidationErrors.Select(e => e.ErrorMessage))
          : result.Errors.Any() ? string.Join(", ", result.Errors) : "Nález nebyl nalezen.";
      }
    }
    catch (OperationCanceledException) when (_cts.IsCancellationRequested)
    {
      return;
    }
    catch (Exception ex)
    {
      _actionSuccess = false;
      _actionMessage = $"Stav nálezu se nepodařilo změnit: {ex.Message}";
    }
    finally
    {
      _saving = false;
    }
  }

  /// <summary>
  /// Vrátí kopii zhodnocení, ve které je nález nahrazen aktualizovanou verzí.
  /// </summary>
  public static DeploymentReviewDTO ReplaceFinding(DeploymentReviewDTO review, DeploymentReviewFindingDTO updated)
    => review with { Findings = review.Findings.Select(f => f.Id == updated.Id ? updated : f).ToList() };

  /// <inheritdoc/>
  public void Dispose()
  {
    _cts.Cancel();
    _cts.Dispose();
  }
}

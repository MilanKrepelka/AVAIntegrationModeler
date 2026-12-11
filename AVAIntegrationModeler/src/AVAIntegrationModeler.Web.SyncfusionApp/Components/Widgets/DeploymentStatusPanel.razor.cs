using AVAIntegrationModeler.API.Client;
using AVAIntegrationModeler.Contracts.Deployments;
using Microsoft.AspNetCore.Components;

namespace AVAIntegrationModeler.Web.SyncfusionApp.Components.Widgets;

/// <summary>
/// Panel se stavem nasazení: aktuální stav, kdo je na tahu, ruční změna stavu s poznámkou a historie změn.
/// </summary>
public partial class DeploymentStatusPanel : ComponentBase, IDisposable
{
  private readonly CancellationTokenSource _cts = new();
  private DeploymentStatus? _status;
  private DateTime? _statusChangedAtUtc;
  private DeploymentStatus _selectedStatus;
  private string? _note;
  private List<DeploymentStatusChangeDTO> _history = new();
  private bool _showHistory;
  private bool _loading;
  private bool _saving;
  private string? _error;
  private string? _message;
  private bool _success;
  private string? _loadedCode;

  /// <summary>Klient API.</summary>
  [Inject] private IAVAIntegrationModelerApiClient ApiClient { get; set; } = default!;

  /// <summary>Kód nasazení.</summary>
  [Parameter, EditorRequired] public string DeploymentCode { get; set; } = string.Empty;

  /// <summary>Volá se po ruční změně stavu.</summary>
  [Parameter] public EventCallback<DeploymentStatus> OnStatusChanged { get; set; }

  /// <inheritdoc/>
  protected override async Task OnParametersSetAsync()
  {
    if (string.IsNullOrEmpty(DeploymentCode) || DeploymentCode == _loadedCode)
      return;
    _loadedCode = DeploymentCode;
    await RefreshAsync();
  }

  /// <summary>
  /// Znovu načte stav a historii (volá i stránka po akcích, které stav mění automaticky – upload, ukončení vývoje).
  /// </summary>
  public async Task RefreshAsync()
  {
    _loading = true;
    _error = null;
    try
    {
      var deployment = await ApiClient.GetDeployment(DeploymentCode, _cts.Token);
      _status = deployment.Status;
      _statusChangedAtUtc = deployment.StatusChangedAtUtc;
      _selectedStatus = deployment.Status;
      _history = await ApiClient.GetDeploymentStatusHistory(DeploymentCode, _cts.Token);
    }
    catch (OperationCanceledException) when (_cts.IsCancellationRequested)
    {
      return;
    }
    catch (Exception ex)
    {
      _error = $"Stav nasazení se nepodařilo načíst: {ex.Message}";
    }
    finally
    {
      _loading = false;
      await InvokeAsync(StateHasChanged);
    }
  }

  private void ToggleHistory() => _showHistory = !_showHistory;

  /// <summary>
  /// Ručně změní stav nasazení přes API.
  /// </summary>
  private async Task ChangeStatusAsync()
  {
    _saving = true;
    _message = null;
    try
    {
      var result = await ApiClient.ChangeDeploymentStatus(
        DeploymentCode,
        new ChangeDeploymentStatusDTO { Status = _selectedStatus, Note = _note, ChangedBy = "Modeler" },
        _cts.Token);

      _success = result.IsSuccess;
      if (result.IsSuccess)
      {
        _message = $"Stav změněn na „{ViewModels.DeploymentStatusDisplay.StatusText(result.Value.Status)}“.";
        _note = null;
        await RefreshAsync();
        await OnStatusChanged.InvokeAsync(result.Value.Status);
      }
      else
      {
        _message = result.ValidationErrors.Any()
          ? string.Join(", ", result.ValidationErrors.Select(e => e.ErrorMessage))
          : result.Errors.Any() ? string.Join(", ", result.Errors) : "Nasazení nebylo nalezeno.";
      }
    }
    catch (OperationCanceledException) when (_cts.IsCancellationRequested)
    {
      return;
    }
    catch (Exception ex)
    {
      _success = false;
      _message = $"Stav se nepodařilo změnit: {ex.Message}";
    }
    finally
    {
      _saving = false;
    }
  }

  /// <inheritdoc/>
  public void Dispose()
  {
    _cts.Cancel();
    _cts.Dispose();
  }
}

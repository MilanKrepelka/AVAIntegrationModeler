using AVAIntegrationModeler.Contracts.Deployments;
using AVAIntegrationModeler.Contracts.DTO;

namespace AVAIntegrationModeler.UseCases.Deployments.Status;

/// <summary>
/// Příkaz: změní stav nasazení.
/// </summary>
/// <param name="DeploymentCode">Kód nasazení.</param>
/// <param name="Status">Nový stav.</param>
/// <param name="Note">Poznámka.</param>
/// <param name="ChangedBy">Kdo stav mění (null = „Modeler“).</param>
/// <param name="IsAutomatic">Zda jde o automatický přechod.</param>
/// <param name="AllowedFrom">Povolené výchozí stavy (null = libovolný – ruční změna).</param>
public record ChangeDeploymentStatusCommand(
  string DeploymentCode,
  DeploymentStatus Status,
  string? Note,
  string? ChangedBy,
  bool IsAutomatic = false,
  IReadOnlySet<DeploymentStatus>? AllowedFrom = null) : Ardalis.SharedKernel.ICommand<Result<DeploymentDTO>>;

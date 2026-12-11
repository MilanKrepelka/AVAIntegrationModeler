namespace AVAIntegrationModeler.Contracts.DeploymentReviews;

/// <summary>
/// Verdikt zhodnocení nasazení.
/// </summary>
public enum ReviewVerdict
{
  /// <summary>Nasazení je v pořádku a může pokračovat dál.</summary>
  Approved = 0,

  /// <summary>Nasazení obsahuje nálezy, které musí analytik opravit.</summary>
  ChangesRequested = 1
}

/// <summary>
/// Závažnost nálezu zhodnocení (odpovídá kontrolnímu seznamu VDM).
/// </summary>
public enum ReviewFindingSeverity
{
  /// <summary>Chyba – analytik musí opravit v Modeleru.</summary>
  Error = 0,

  /// <summary>Varování – analytik posoudí a rozhodne.</summary>
  Warning = 1,

  /// <summary>Procesní nález – opravuje programátor (skripty, PR).</summary>
  Process = 2,

  /// <summary>Informace – nic se nemusí dělat.</summary>
  Info = 3
}

/// <summary>
/// Stav nálezu zhodnocení.
/// </summary>
public enum ReviewFindingStatus
{
  /// <summary>Nález čeká na vyřešení.</summary>
  Open = 0,

  /// <summary>Nález byl vyřešen (ručně nebo automaticky v dalším kole).</summary>
  Resolved = 1,

  /// <summary>Nález byl zamítnut jako záměr – v dalších kolech se nehlásí jako otevřený.</summary>
  Dismissed = 2
}

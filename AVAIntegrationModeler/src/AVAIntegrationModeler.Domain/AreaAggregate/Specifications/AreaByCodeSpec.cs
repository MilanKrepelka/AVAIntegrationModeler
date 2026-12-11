using AVAIntegrationModeler.Domain.AreaAggregate;

namespace AVAIntegrationModeler.Domain.AreaAggregate.Specifications;

/// <summary>
/// Specifikace pro vyhledání oblasti podle kódu. Najde přesnou shodu kódu, jinak porovná bez ohledu na velikost písmen
/// (u SQLite jen písmena bez diakritiky – UPPER v SQLite diakritiku nepřevádí, proto je přesná shoda nutná pro kódy s diakritikou).
/// </summary>
public class AreaByCodeSpec : Specification<Area>
{
  public AreaByCodeSpec(string code) =>
    Query.Where(a => a.Code == code || a.Code.ToUpper() == code.ToUpper());
}

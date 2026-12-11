using AVAIntegrationModeler.Domain.ScenarioAggregate;

namespace AVAIntegrationModeler.Domain.ScenarioAggregate.Specifications;

/// <summary>
/// Specifikace pro vyhledání scénáře podle kódu. Najde přesnou shodu kódu, jinak porovná bez ohledu na velikost písmen
/// (u SQLite jen písmena bez diakritiky – UPPER v SQLite diakritiku nepřevádí, proto je přesná shoda nutná pro kódy s diakritikou).
/// </summary>
public class ScenarioByCodeSpec : Specification<Scenario>
{
  public ScenarioByCodeSpec(string scenarioCode) =>
    Query
        .Where(scenario => scenario.Code == scenarioCode || scenario.Code.ToUpper() == scenarioCode.ToUpper());
}

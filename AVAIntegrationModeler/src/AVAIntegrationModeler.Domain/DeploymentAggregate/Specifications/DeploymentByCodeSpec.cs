namespace AVAIntegrationModeler.Domain.DeploymentAggregate.Specifications;

/// <summary>
/// Specifikace pro vyhledání nasazení podle kódu. Najde přesnou shodu kódu, jinak porovná bez ohledu na velikost písmen
/// (u SQLite jen písmena bez diakritiky – UPPER v SQLite diakritiku nepřevádí, proto je přesná shoda nutná pro kódy s diakritikou).
/// </summary>
public class DeploymentByCodeSpec : Specification<Deployment>
{
  public DeploymentByCodeSpec(string code) =>
    Query.Where(d => d.Code == code || d.Code.ToUpper() == code.ToUpper()).Include(d => d.DataModels);
}

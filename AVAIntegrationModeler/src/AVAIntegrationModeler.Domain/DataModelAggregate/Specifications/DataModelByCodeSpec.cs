using AVAIntegrationModeler.Domain.DataModelAggregate;

namespace AVAIntegrationModeler.Domain.DataModelAggregate.Specifications;

/// <summary>
/// Specifikace pro vyhledání datového modelu podle kódu. Najde přesnou shodu kódu, jinak porovná bez ohledu na velikost písmen
/// (u SQLite jen písmena bez diakritiky – UPPER v SQLite diakritiku nepřevádí, proto je přesná shoda nutná pro kódy s diakritikou).
/// </summary>
public class DataModelByCodeSpec : Specification<DataModel>
{
  public DataModelByCodeSpec(string code) =>
    Query.Where(dataModel => dataModel.Code == code || dataModel.Code.ToUpper() == code.ToUpper());
}

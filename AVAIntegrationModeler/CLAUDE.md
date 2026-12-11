# CLAUDE.md

Tento soubor poskytuje pokyny pro Claude Code (claude.ai/code) při práci s kódem v tomto repozitáři.

## Sestavení a spuštění

```powershell
# Sestavení celého solution
dotnet build AVAIntegrationModeler.sln

# Spuštění API (naslouchá na http://0.0.0.0:5005)
dotnet run --project src/AVAIntegrationModeler.API

# Spuštění Blazor UI
dotnet run --project src/AVAIntegrationModeler.Web.SyncfusionApp

# Spuštění přes .NET Aspire (orchestruje obojí)
dotnet run --project src/AVAIntegrationModeler.AspireHost
```

## Testování

```powershell
# Spuštění všech testů
dotnet test AVAIntegrationModeler.sln

# Spuštění konkrétního testovacího projektu
dotnet test tests/AVAIntegrationModeler.FunctionalTests
dotnet test tests/AVAIntegrationModeler.IntegrationTests
dotnet test src/AVAIntegrationModeler.Domain.Test

# Spuštění jednoho testu nebo třídy
dotnet test --filter "FullyQualifiedName~ScenarioAddTest"
```

## EF Migrace

Spouštět z adresáře `src/AVAIntegrationModeler.API`:

```powershell
dotnet ef migrations add NAZEV_MIGRACE -c AppDbContext -p ../AVAIntegrationModeler.Infrastructure/AVAIntegrationModeler.Infrastructure.csproj -s AVAIntegrationModeler.API.csproj -o Data/Migrations

dotnet ef database update -c AppDbContext -p ../AVAIntegrationModeler.Infrastructure/AVAIntegrationModeler.Infrastructure.csproj -s AVAIntegrationModeler.API.csproj
```

## NuGet zdroje

Balíčky `ASOL.*` pocházejí z privátního Azure Artifacts feedu nakonfigurovaného v `nuget.config`. Pro obnovení balíčků je potřeba přístup k `https://pkgs.dev.azure.com/avaspace/feed/_packaging/feed/nuget/v3/index.json`.

## Architektura

Řešení je postaveno na **Clean Architecture / DDD** šabloně [Ardalis.CleanArchitecture](https://github.com/ardalis/CleanArchitecture). Směr závislostí: `API → UseCases → Domain ← Infrastructure`.

### Projekty

| Projekt | Role |
|---|---|
| `Domain` | Agregáty, entity, hodnotové objekty, doménové události, specifikace, doménová rozhraní |
| `UseCases` | MediatR příkazy/dotazy, DTO, rozhraní query služeb, mappery |
| `Infrastructure` | EF Core (`AppDbContext`), implementace repozitáře (`EfRepository`), query služby, migrace, email |
| `API` | FastEndpoints (vzor REPR), Swagger, registrace služeb |
| `Contracts` | Sdílená request/response DTO, enumy, options — používáno z API, UseCases i AVAPlace |
| `AVAPlace` | Integrační vrstva na externí ASOL DataService (multi-tenant HTTP klient) |
| `Web.SyncfusionApp` | Blazor Server UI s Syncfusion komponentami |
| `API.Client` | Generovaný HTTP klient pro API — používán v integračních testech a externími konzumenty |
| `Localization` | Lokalizační textové zdroje |
| `ServiceDefaults` | Sdílené výchozí nastavení .NET Aspire (OpenTelemetry, health checks); obsahuje `FluentClientFactory` / `IFluentClientFactory` — abstrakce nad typovanými HTTP klienty, používaná v `AVAPlace` i `API.Client` |

### Klíčové doménové koncepty

- **Scenario** — integrační scénář propojující vstupní Feature s výstupní Feature; identifikován přes `Code` (string) a `Id` (Guid)
- **Feature** — integrační feature složená z vložených sub-featur a datových modelů
- **DataModel / DataModelField** — definice datového schématu
- **IntegrationsMap / IntegrationMapItem** — mapování integračních scénářů na oblasti
- **Area** — organizační seskupení. Lze smazat (`DELETE /Areas/{Datasource}/{AreaCode}`) — `DataModel.AreaId` a `IntegrationsMap.AreaId` jsou nullable FK s `OnDelete(DeleteBehavior.SetNull)`, takže smazání oblasti odkazy vynuluje (nesmaže odkazující entity). `DeleteAreaHandler` po smazání invaliduje cache jak `IAreasQueryService`, tak `IDataModelQueryService` (jinak by DataModel cache držela zastaralé `AreaId`).

### Zhodnocení nasazení (DeploymentReview)

Agregát `DeploymentReview` (`Domain/DeploymentReviewAggregate`) je výsledek jednoho **kola** kontroly nasazení podle kontrolního seznamu VDM (`C:\AIDevelopement\VyvojVDM\KONTROLNI_SEZNAM_VDM.md`). Zapisuje ho programátor (Claude) po kontrole exportu, analytik v UI nálezy označuje.

- Kolo: `Round` (1, 2, … – přiděluje server, unikátní index `DeploymentId + Round`), `Verdict` (`Approved` / `ChangesRequested`), `Author`, `Summary`, `CreatedAtUtc`. Smazání nasazení smaže kaskádou i zhodnocení.
- Nález (`DeploymentReviewFinding`): `RuleCode` (např. `D2a`), `Severity` (`Error`/`Warning`/`Process`/`Info`), `ModelCode`/`ModelId`, `FieldName`, `Message`, `Suggestion`, `Status` (`Open`/`Resolved`/`Dismissed`), `ResolutionNote`.
- Párování nálezů mezi koly: `MatchKey` = pravidlo + model + pole (bez ohledu na velikost písmen). Při založení nového kola (`CreateDeploymentReviewHandler`) se **zamítnuté** nálezy předchozího kola převezmou jako zamítnuté a **otevřené** nálezy předchozího kola, které v novém kole chybí, se automaticky vyřeší.
- Enumy se v DB ukládají jako text. `DeploymentDTO` nese jen pro čtení souhrn posledního kola (`LatestReviewVerdict`, `LatestReviewRound`, `LatestReviewAtUtc`, `LatestReviewOpenFindings`) – doplňuje ho `DeploymentsQueryService`; změny zhodnocení proto invalidují cache nasazení.
- API (vše `AllowAnonymous`): `POST /Deployments/{code}/reviews` (tělo `{ "review": { … } }`), `GET /Deployments/{code}/reviews`, `GET /Deployments/{code}/reviews/latest` (404 bez zhodnocení), `PUT /Deployments/{code}/reviews/{reviewId}/findings/{findingId}` (tělo `{ "status", "resolutionNote" }`).
- UI: sloupec „Zhodnocení“ v přehledu `/deployments`, widget `DeploymentReviewPanel` na `DeploymentEdit` (výběr kola, filtry, Vyřešeno / Zamítnout / Znovu otevřít) a verdikt v kroku 2 průvodce vývojem.

### Stav nasazení (DeploymentStatus)

`Deployment.Status` (`Contracts.Deployments.DeploymentStatus`, v DB jako text, výchozí `HandedOver`) a `StatusChangedAtUtc`. Každá změna se zapisuje do historie `DeploymentStatusChange` (tabulka `DeploymentStatusChanges`: z → do, kdy, kdo, poznámka, `IsAutomatic`; kaskádové mazání s nasazením).

| Stav | Text v UI | Čeká na |
|---|---|---|
| `HandedOver` | Předáno ke kontrole | programátor |
| `ChangesRequested` | K opravě | analytik |
| `DocumentationReview` | Dokumentace ke schválení | analytik |
| `ApprovedByAnalyst` | Schváleno analytikem | programátor |
| `WithArchitect` | U architekta | architekt |
| `Deployed` | Nasazeno | – |
| `Cancelled` | Zrušeno | – |

- **Ruční změna** je povolená z libovolného stavu do libovolného (`PUT /Deployments/{code}/status`, tělo `{ "status", "note", "changedBy" }` → `DeploymentDTO`; panel `DeploymentStatusPanel` na `DeploymentEdit`). Stav `Deployed` se nastavuje jen ručně.
- **Automatické přechody** (`UseCases/Deployments/Status/DeploymentStatusWorkflow` – jen z vyjmenovaných stavů, jinak se stav nemění):
  - zhodnocení s verdiktem K opravě → `ChangesRequested` (z `HandedOver`, `DocumentationReview`, `ApprovedByAnalyst`),
  - úspěšné nahrání do AVAPlace bez chyb → `DocumentationReview` (z `HandedOver`, `ChangesRequested`),
  - Ukončit vývoj → `WithArchitect` (ze všech kromě `WithArchitect`, `Deployed`, `Cancelled`).
- Historie: `GET /Deployments/{code}/status-history` (od nejnovější, 404 pro neznámé nasazení).
- Migrace `AddDeploymentStatus` nastaví existujícím nasazením s vyplněným `LastDeploymentDateTime` stav `Deployed`.
- **Pozor v `DeploymentRepository`:** přepnutí entity z `Modified` na `Unchanged` v EF Core vrací hodnoty v paměti na původní. `ChangeStatusAndSaveAsync` proto nejdřív volá `OriginalValues.SetValues(CurrentValues)`. `SyncDataModelsAndSaveAsync` to nedělá, a proto handlery staví DTO před jeho voláním.

**Pozor na testy s databází:** `AppDbContext(options, dispatcher)` nevolá `base(options)`, takže předané options ignoruje a `OnConfiguring` vždy otevře soubor `app.db` v pracovní složce (i u `UseInMemoryDatabase`). Izolovaný test proto potřebuje odvozený kontext s přepsaným `OnConfiguring` (vzor `DeploymentReviewPersistenceTests`).

### Enum Datasource

Všechny query služby a handlery přijímají parametr `Datasource` (`Database` nebo `AVAPlace`). Ten určuje, zda se data čtou z lokální SQLite databáze nebo z externí ASOL DataService přes `AVAPlace`. Multi-tenant HTTP volání zajišťuje `IntegrationDataProvider` v projektu `AVAPlace`.

### Vzor CQRS

- **Příkazy** (mutace): `Create/Update/DeleteScenario`, `Create/Update/DeleteContributor` — používají repozitář (`IRepository<T>` z `Ardalis.Specification`)
- **Dotazy** (jen čtení): zpracovávány dedikovanými rozhraními `IXxxQueryService` (definovanými v `UseCases`, implementovanými v `Infrastructure` nebo `AVAPlace`), obcházejí vzor repozitáře pro efektivitu
- Query služby implementují `ICacheableQueryService` s metodou `InvalidateCache(Datasource)` pro správu cache

### Pojmenování API endpointů

Endpointy sledují vzor FastEndpoints REPR. Každý endpoint je třída končící `Endpoint` ve složce pojmenované podle agregátu (např. `API/Scenarios/Create.cs`). Příslušné request, response a validační typy leží ve stejné složce s prefixem operace (např. `Create.CreateScenarioRequest.cs`).

### Validace

Validace probíhá na dvou úrovních:
1. **FastEndpoints validátory** na request typech (FluentValidation, v `API`)
2. **Guard klauzule** (`Ardalis.GuardClauses`) uvnitř setterů doménových entit
3. **Doménové validační služby** (`IDomainEntityValidationService<T>`) pro pravidla přes více entit, registrované v `InfrastructureServiceExtensions.AddDomainValidationServices`

Výsledky proudí jako `Ardalis.Result<T>` — endpointy mapují `ResultStatus.Invalid` → 400, `ResultStatus.Conflict` → 409.

`ResultError(string Code, string Message, string? Field)` je sealed record pro typované předávání chyb mezi vrstvami.

#### Doménové validační služby (IDomainEntityValidationService<T>)

Každý agregát s Create/Update commandy má vlastní implementaci `IDomainEntityValidationService<T>` v `src/AVAIntegrationModeler.Infrastructure/ValidationServices/`:

| Agregát | Validátor | Pravidlo |
|---|---|---|
| `Area` | `AreaValidationService` | Unikátnost `Code` (Create i Update, mimo vlastní záznam) |
| `DataModel` | `DataModelValidationService` | Unikátnost `Code` (Create i Update, mimo vlastní záznam) |
| `Deployment` | `DeploymentValidationService` | Unikátnost `Code` (Create i Update, mimo vlastní záznam) |
| `Scenario` | `ScenarioValidationService` | Unikátnost `Code` (Create i Update, mimo vlastní záznam) |
| `Contributor` | `ContributorValidationService` | Žádné — pass-through (`Result.Success()`), Contributor nemá kód |
| `DataModelRecord` | `DataModelRecordValidationService` | Žádné — pass-through, `ExternalId` dnes nemá vynucenou unikátnost |

`Feature` a `IntegrationsMap` validátor nemají — v `UseCases` pro ně neexistuje Create/Update handler (jsou jen pro čtení).

**Vzor implementace** (Area/DataModel/Deployment/Scenario): `ValidateForCreate` kontroluje unikátnost `Code` i `Id` (typicky přes `IRepository<T>` + existující `XByCodeSpec` specifikaci); `Validate` (pro Update) kontroluje unikátnost `Code` s vyloučením vlastního `Id` — díky tomu nelze přejmenováním vytvořit duplicitní kód. Handler po zavolání validátoru dělá:
```csharp
var validationResult = await xValidationService.Validate(datasource, entity, ct);
if (!validationResult.IsSuccess)
  return validationResult; // implicitní konverze Result → Result<T> zachová Status (Invalid/Conflict/...)
```

### LocalizedValue

`LocalizedValue` je hodnotový objekt s vlastnostmi `CzechValue` a `EnglishValue`. Definován jako DTO v `Contracts.DTO.LocalizedValue` a rozšířen v `Domain.ValueObjects.LocalizedValue`. Používá se pro veškerý uživatelský text na doménových entitách (Name, Description).

### Doménové základní typy

Všechny agregáty dědí z `EntityBase` a implementují `IAggregateRoot` (z `Ardalis.SharedKernel`). Hodnotové objekty dědí z `ValueObject`. `Domain` projekt používá globální using direktivy pro celý Ardalis stack: `GuardClauses`, `Result`, `SharedKernel`, `SmartEnum`, `Specification`, `MediatR`.

### Doménové události

Doménové události dědí z `DomainEventBase`. Handlery jsou MediatR notification handlery umístěné v `Aggregate/Events/` a `Aggregate/Handlers/`. `EventDispatcherInterceptor` (EF Core `SaveChangesInterceptor` v `Infrastructure`) automaticky dispatchuje doménové události po každém `SaveChanges`.

### Specifikace

Query specifikace dědí z `Specification<T>` (`Ardalis.Specification`), např. `ScenarioByIdSpec`, `ScenarioByCodeSpec`, `FeatureByIdSpec`. Používají se v command handlerech pro načítání entit přes `IRepository<T>`.

### Mapování

`IMapper<TDomainEntity, TDTO, TSelf>` v `UseCases` využívá C# 11 statické abstraktní členy rozhraní — `MapToDTO` a `MapToEntity` jsou implementovány jako statické metody na konkrétních mapper třídách. Paralelní `IMapper` existuje také v `Contracts`.

### AVAPlace vrstva

`IIntegrationDataProvider` (v `Contracts/AVAPlace/`) je primární kontrakt pro načítání dat z externí ASOL DataService. Implementován třídou `IntegrationDataProvider` v projektu `AVAPlace`. `CustomDataServiceClient` zajišťuje samotná HTTP volání. Multi-tenant kontext proudí přes `IntegrationDataProvider`.

### Sjednocení identifikátorů s AVAPlace

**Každá entita importovaná z AVAPlace musí mít v lokální databázi stejné `Id`, jaké má v AVAPlace.** Nikdy negenerovat `Guid.NewGuid()` pro Id importované entity — vždy použít Id z příchozího DTO.

Výjimka: AVAPlace občas posílá `Guid.Empty`. V takovém případě `Guid.NewGuid()` je přijatelné (Guard clause `Guard.Against.Default` by jinak vyhodila výjimku). Stejně tak `Guid.Empty` v kolekcích referencí (např. `ReferencedEntityTypeIds`) je nutné filtrovat (`.Where(id => id != Guid.Empty)`).

Pokud byl záznam dříve importován s chybným Id, import service provede rekonciliaci: smaže starý záznam a vytvoří nový se správným Id z AVAPlace.

### Testovací projekty

Testy jsou rozloženy mezi kolocované projekty (v `src/`) a separátní projekty (v `tests/`):

| Projekt | Co testuje |
|---|---|
| `Domain.Test` (`src/`) | Doménové agregáty (Area, Contributor, DataModel, Feature, Scenario), ValueObjects |
| `Infrastructure.Test` (`src/`) | EF datová vrstva přes SQLite fixture; query služby (ListFeatures, ListScenarios); DataModelTree |
| `UseCases.Test` (`src/`) | Mapper třídy (AreaMapper, DataModelMapper, FeatureMapper, LocalizedValueMapper) |
| `API.Client.Test` (`src/`) | Klientské integrační testy přes `AVAIntegrationModelerAPIFactory` |
| `AVAPlaceTests` (`src/`) | Live integrační testy proti AVAPlace demo prostředí; mapper třídy a `IntegrationDataProvider` |
| `FunctionalTests` (`tests/`) | API endpointy přes `CustomWebApplicationFactory` (Contributors, Scenarios); AVAPlace HTTP klient |
| `IntegrationTests` (`tests/`) | EF repozitář přes SQLite; Scenario CRUD |
| `UnitTests` (`tests/`) | Doménové agregáty, doménové služby, UseCase handlery, Web mapování, FluentClientFactory |
| `AspireTests` (`tests/`) | Aspire orchestration smoke test |

## UI — Web.SyncfusionApp

Blazor Server aplikace (.NET 9, `InteractiveServer` render mode). Všechny stránky jsou implementovány jako partial třídy se souborem code-behind (`*.razor` + `*.razor.cs`).

### Syncfusion komponenty

Projekt používá [Syncfusion Blazor](https://www.syncfusion.com/blazor-components). Licence se registruje v `Program.cs` přes `SyncfusionLicenseProvider.RegisterLicense(...)`. Komponenty jsou zaregistrovány přes `builder.Services.AddSyncfusionBlazor()`.

Hlavní používané komponenty:

| Komponenta | Balíček | Použití |
|---|---|---|
| `SfGrid<T>` | `Syncfusion.Blazor.Grid` | Seznamy (Scenarios, Features, DataModels) |
| `SfDiagramComponent` + `RadialTree` layout | `Syncfusion.Blazor.Diagram` | Diagram scénáře, strom datového modelu |
| `SfDropDownList<TItem,TValue>` | `Syncfusion.Blazor.DropDowns` | Výběry na formuláři ScenarioEdit |
| `SfTextBox`, `SfTextArea` | `Syncfusion.Blazor.Inputs` | Textové vstupy na formulářích |
| `SfRadioButton`, `SfCheckBox`, `SfButton` | `Syncfusion.Blazor.Buttons` | Akce a přepínače |
| `SfToast` | `Syncfusion.Blazor.Notifications` | Zpětná vazba — pouze na list stránkách (kopírovat ID). **Na edit formulářích nepoužívat** — způsobuje `removeChild` crash při navigaci. |
| `SfToolbar` | `Syncfusion.Blazor.Navigations` | Nástrojová lišta na Scenarios |

Globální `@using Syncfusion.Blazor` a `@using Syncfusion.Blazor.Diagram` jsou v `_Imports.razor`; ostatní namespace se přidávají lokálně.

### Stránky a routy

| Stránka | Route | Popis |
|---|---|---|
| `Features.razor` | `/features` | SfGrid seznam integrčních features |
| `DataModels.razor` | `/datamodels` | SfGrid seznam datových modelů s detail template |
| `DataModelMap.razor` | `/datamodelmap/{modelId:guid}` | Radiální strom referencí datového modelu (SfDiagramComponent) |
| `Scenarios.razor` | `/scenarios` | SfGrid seznam scénářů |
| `ScenarioEdit.razor` | `/scenarioedit/{ds}/{code}` nebo `/scenarioedit/{ds}` | Formulář pro vytvoření / editaci scénáře |
| `ScenariosMap.razor` | `/scenariomap/{ds}/{code}` | Diagram scénáře (SfDiagramComponent, RadialTree) |
| `Areas.razor` | `/areas` | SfGrid seznam oblastí |
| `AreaEdit.razor` | `/areaedit/{code}` nebo `/areaedit` | Formulář pro vytvoření / editaci oblasti (inline alert, bez SfToast) |

Složka `Components/Pages/ComponentsSyncfusion/` (~40 souborů) je **pouze referenční demo** Syncfusion Template Studio — není součástí navigace aplikace.

### Sdílené vzory UI

**`IPageListBase`** — rozhraní pro list stránky s `IsLoading`, `Datasource`, `FilterString`. Implementováno v `Scenarios` a `Features`.

**`DataSourceSelector`** (widget) — dva `SfRadioButton` pro přepínání mezi `Datasource.Database` a `Datasource.AVAPlace`. Parametry: `@bind-Selected`, `OnChanged` (typovaný callback s `Datasource` enum), `LabelText`, `CssClass`.

**`SuccessErrorToast`** (widget) — **NEPOUŽÍVAT na edit formulářích.** `SfToast` způsobuje `removeChild` crash při navigaci pryč ze stránky. Místo toho použít inline Bootstrap alert (`_saveMessage` / `_saveSuccess` state + `<div class="alert alert-success/danger">`).

### Vzor zprávy o uložení na edit formulářích

Každá edit stránka musí zobrazit zprávu o výsledku uložení. Vzor je jednotný pro všechny edit stránky (AreaEdit, DataModelEdit, DataModelRecordEdit, ScenarioEdit):

**code-behind (`.razor.cs`)**:
```csharp
private string? _saveMessage;
private bool _saveSuccess;

private async Task SaveAsync()
{
  // ...
  var result = await _apiClient.CreateXxx(...) / UpdateXxx(...);
  if (_disposed) return;
  _saveSuccess = result.IsSuccess;
  _saveMessage = result.IsSuccess
    ? $"Xxx {dto.Code} byl(a) {(IsNew ? "vytvořen(a)" : "uložen(a)")}."
    : result.IsInvalid()
      ? string.Join(", ", result.ValidationErrors.Select(e => e.ErrorMessage))
      : string.Join(", ", result.Errors);
  // ...
}
```

**šablona (`.razor`)** — umístit před tlačítka Uložit/Zpět:
```razor
@if (_saveMessage is not null)
{
    <div class="alert @(_saveSuccess ? "alert-success" : "alert-danger")" style="margin-top:16px">
        @_saveMessage
    </div>
}
```

### Tlačítko „Přidat" v toolbaru SfGrid

Akce vytvoření nového záznamu **patří dovnitř toolbaru SfGrid** jako `ToolbarItem`, ne jako samostatné `SfButton` mimo grid. Všechny list stránky s odpovídající edit stránkou tento vzor dodržují (Areas, Scenarios, DataModels).

```razor
<SfGrid ...>
    <Syncfusion.Blazor.Navigations.SfToolbar>
        <Syncfusion.Blazor.Navigations.ToolbarItems>
            <Syncfusion.Blazor.Navigations.ToolbarItem
                Text="Přidat oblast"
                PrefixIcon="e-icons e-add"
                Id="AddNew"
                OnClick="AddNew">
            </Syncfusion.Blazor.Navigations.ToolbarItem>
        </Syncfusion.Blazor.Navigations.ToolbarItems>
    </Syncfusion.Blazor.Navigations.SfToolbar>
    ...
</SfGrid>
```

Handler musí mít signaturu `void Handler(Syncfusion.Blazor.Navigations.ClickEventArgs args)`.  
Výjimky, kde tlačítko může zůstat vně: kontextové akce závislé na výběru (např. DataModelRecords — "Přidat záznam" závisí na vybraném modelu).

### Vzor pro list stránky (SfGrid + načítání dat)

**Rendermode**: List stránky s `SfGrid` a stránky s `SfDiagramComponent` **vždy** používají `@rendermode @(new InteractiveServerRenderMode(prerender: false))`. **Nikdy nepoužívat `@rendermode InteractiveServer`** (= `prerender: true`) na stránkách se Syncfusion komponentami — prerender vykreslí statické HTML bez JS před připojením SignalR circuit:
- `SfGrid`: dvojitá inicializace, přehled je prázdný po navigaci zpět, probliknutí nefiltrovaných dat
- `SfDiagramComponent`: texty uzlů nejsou centrované při prvním načtení, opraví se až po F5

**Načítání dat**: Vždy vytvořit novou instanci listu a přiřadit ji (ne mutovat existující):
```csharp
// ✅ SPRÁVNĚ — nová instance, SfGrid detekuje změnu reference
var newList = new List<AreaListViewModel>();
// ... naplnit newList ...
AreasList = newList;

// ❌ ŠPATNĚ — SfGrid nedetekuje mutaci stejné instance
AreasList.Clear();
AreasList.Add(...);
```

**StateHasChanged**: Používat `await InvokeAsync(StateHasChanged)` místo přímého `StateHasChanged()`.

**Grid Refresh**: Po přiřazení nového listu volat `if (Grid != null) await Grid.Refresh()` pro explicitní reload gridu.

**Vzorový LoadItemsAsync** (viz `Areas.razor.cs`, `DataModels.razor.cs`):
```csharp
IsLoading = true;
await InvokeAsync(StateHasChanged);
var newList = new List<TViewModel>();
// ... načíst data, naplnit newList ...
DataList = newList;
// finally:
IsLoading = false;
await InvokeAsync(StateHasChanged);
if (Grid != null) await Grid.Refresh();
```

### Navigace zpět a `returnUrl`

Každá stránka s tlačítkem Zpět (`GoBack` / `NavigateBack`) **musí** implementovat query parametr `returnUrl`. Bez něj Zpět vždy skáče na napevno zakódovaný výchozí přehled, což je špatně pokaždé, když je stránka otevřena odjinud.

#### Povinný vzor pro každou novou stránku s tlačítkem Zpět

**code-behind (`.razor.cs`)**:
```csharp
// Povinný query parametr — musí být na každé stránce s tlačítkem Zpět
[SupplyParameterFromQuery(Name = "returnUrl")] public string? ReturnUrl { get; set; }

private void GoBack()
{
    if (!string.IsNullOrEmpty(ReturnUrl))
        NavigationManager.NavigateTo(ReturnUrl);
    else
        NavigationManager.NavigateTo("/vychozi-prehled"); // fallback pro přímý vstup
}
```

#### Povinný vzor pro každého volajícího

Každé tlačítko / odkaz, které naviguje na jinou stránku a ta stránka má Zpět, **musí předat `returnUrl`** odpovídající aktuální stránce:

```csharp
// Navigace s returnUrl — povinné kdykoli cílová stránka má tlačítko Zpět
NavigationManager.NavigateTo($"/datamodeledit/Database/{id}?returnUrl=/datamodelmap/{id}");
```

Pokud cílová stránka přijímá i jiné query parametry, řetěz je spojíš `&`:
```csharp
NavigationManager.NavigateTo($"/datamodeledit/Database?areaId={areaId}&returnUrl=/areamap/{areaId}");
```

#### Stránky s implementovaným `returnUrl`

| Stránka | Výchozí zpět (fallback) |
|---|---|
| `DataModelEdit` | `/datamodels/{datasource}` |
| `DataModelChanges` | `/datamodels/database` |

#### Kdo předává `returnUrl` (přehled volajících)

| Volající | Cíl | `returnUrl` |
|---|---|---|
| `AreaMap.razor` | `DataModelEdit` (nový model) | `/areamap/{areaId}` |
| `DataModelMap.razor` | `DataModelEdit` (edit modelu) | `/datamodelmap/{modelId}` |
| `DeploymentEdit.razor` | `DataModelChanges` (oba výskyty) | `/deploymentedit/{deploymentCode}` |
| `DeploymentEdit.razor` | `DataModelEdit` (edit modelu, obě tabulky) | `/deploymentedit/{deploymentCode}` |

**Při přidávání nové stránky nebo nového navigačního tlačítka:** zkontroluj, zda cílová stránka má Zpět — pokud ano, přidej `returnUrl`. Chybějící `returnUrl` je bug, ne opomenutí.

### ViewModels a mapování

Stránky pracují s vlastními view modely ze složky `ViewModels/List/` (`ScenarioListViewModel`, `DataModelListViewModel`, `FeatureListViewModel`, `IntegrationMapListViewModel`). Mapování z API response DTO na view modely zajišťují třídy ve složce `Mapping/`.

### Přístup k datům

Stránky injektují `IAVAIntegrationModelerApiClient` (z projektu `API.Client`) pro volání API. `DataModelTree` (namespace `AVAIntegrationModeler.Infrastructure`) builduje rekurzivní strom referencí pro `DataModelMap.razor`.

# Pravidla pro implementaci

## Obecná pravidla
- Dodržuj jmenné konvence Microsoftu a strukturu složek dle existujícího řešení.
- Všech kód musí mít dokumentaci v češtině(XML doc) a být pokrytý testy.
- Všechny nové funkce musí být implementovány v souladu s Clean Architecture A DDD principy.

## Automatické psaní testů pro Compare/Changes funkce

Kdykoli implementuješ nový UseCase handler nebo logiku porovnání (compare, changes, diff), **musíš automaticky** — bez explicitní žádosti — napsat unit testy jako součást implementace. Platí to zejména pro:

- statické třídy s porovnávací logikou (vzor `DataModelComparer`) — testovat přímým voláním metod
- `IQueryHandler` implementace porovnávacích dotazů (`CompareXxxHandler`, `GetXxxChangesSummaryHandler`)

### Kde psát testy

Testy patří do `src/AVAIntegrationModeler.UseCases.Test/` ve složce odpovídající namespace (např. `DataModels/Compare/`).

### Přístup k `internal` třídám

Porovnávací třídy jsou typicky `internal`. Pro jejich přímé testování přidej do `.csproj` projektu UseCases:

```xml
<ItemGroup>
  <AssemblyAttribute Include="System.Runtime.CompilerServices.InternalsVisibleTo">
    <_Parameter1>AVAIntegrationModeler.UseCases.Test</_Parameter1>
  </AssemblyAttribute>
</ItemGroup>
```

Toto je již přidáno v `src/AVAIntegrationModeler.UseCases/AVAIntegrationModeler.UseCases.csproj`.

### Co testovat

| Třída | Co pokrýt |
|---|---|
| `DataModelComparer.BuildComparison` | Same, Different, OnlyInDatabase, OnlyInAvaPlace; Code/Name fallback |
| `DataModelComparer.CompareModelProperties` | Shoda, rozdíly; že Notes a AreaId nejsou porovnávány |
| `DataModelComparer.CompareFields` | Párování dle Name (case-insensitive), deduplicace Guid.Empty, řazení |
| `DataModelComparer.CompareFieldProperties` | Rozdíly v FieldType, ReferencedEntityTypeIds (order-independent) |
| `CompareDataModelHandler` | NotFound, OnlyInDatabase, OnlyInAvaPlace, Different; že se dotazují oba zdroje |
| `GetDeploymentChangesSummaryHandler` | Prázdný seznam, agregace počtů, filtrování Guid.Empty, řazení Models dle Code |

## JSON serializace — exporty

Všechny exportní endpointy v projektu `API` **musí** používat sdílenou instanci `ExportJsonOptions.Instance` z `AVAIntegrationModeler.API.Serialization.ExportJsonOptions` — nikdy nevytvářet lokální `JsonSerializerOptions` v exportních endpointech.

Sdílená instance zajišťuje:
- `WriteIndented = true` — čitelný odsazený výstup
- `JsonStringEnumConverter` — enumy serializovány jako textové názvy (např. `"FieldType": "LookupEntity"` místo `"FieldType": 8`)

```csharp
// ✅ SPRÁVNĚ — použít sdílenou instanci
await JsonSerializer.SerializeAsync(stream, data, ExportJsonOptions.Instance, ct);

// ❌ ŠPATNĚ — lokální options bez StringEnumConverter → enumy jako čísla
private static readonly JsonSerializerOptions _jsonOptions = new() { WriteIndented = true };
```

Soubor: `src/AVAIntegrationModeler.API/Serialization/ExportJsonOptions.cs`

## Adresářová struktura a názvy souborů v ZIP exportech

Exportní endpointy `DataModels/export`, `DataModelRecords/export` a `Deployments/{code}/export` ukládají obsah ZIP archívu podle jednotné konvence:

| Obsah | Cesta v ZIP |
|---|---|
| Definice DataModelu | `datamodels/{Area.Code}/dm-{Model.Name}.json` |
| Záznamy (DataModelRecord) daného DataModelu | `dataobjects/{Area.Code}/qd-{Model.Name}.json` |

- `{Area.Code}` je kód oblasti, do které DataModel patří (`DataModelDTO.AreaId` → `AreaDTO.Code`). Pokud model nemá oblast přiřazenou, použije se adresář `bez-oblasti`.
- Soubor se záznamy obsahuje **JSON pole všech záznamů** daného modelu (nikoli jeden soubor na záznam) — víc záznamů stejného modelu se seskupí do jednoho pole ve stejném souboru.
- Soubor se záznamy vzniká **pouze pokud má model alespoň jeden záznam** — model bez záznamů žádný `dataobjects/...` soubor v ZIPu nemá.
- **`DataModels/export`** a **`Deployments/{code}/export`** exportují pro každý model oba soubory (definici i záznamy, pokud existují) — export DataModelu tedy vždy zahrnuje i jeho DataModelRecordy.
- **`DataModelRecords/export`** exportuje pouze soubory se záznamy (bez definice) — vybrané záznamy se seskupí podle modelu, ke kterému patří.
- **`Fields` definičního DataModelu jsou v exportu vždy seřazena abecedně (case-insensitive) dle `Name`** — řazení zajišťuje přímo `ExportDataModelsHandler`/`ExportDeploymentHandler` (nezávisle na pořadí vráceném dotazovací službou), `DataModelMapper.MapToDefinition` pak stejné řazení zachovává i při mapování na ASOL kontrakt.

### Implementační poznámka

Handlery (`ExportDataModelsHandler`, `ExportDeploymentHandler`) vracejí `ExportResult<object>`, protože jeden ZIP obsahuje entries dvou různých typů dat (`DataModelDTO` pro definici, `List<DataModelRecordDTO>` pro záznamy). API endpoint podle runtime typu `entry.Data` rozhoduje, jak entry serializovat:

```csharp
var payload = entry.Data is DataModelDTO model
  ? DataModelMapper.MapToDefinition(model)
  : entry.Data;
await JsonSerializer.SerializeAsync(entryStream, payload, ExportJsonOptions.Instance, ct);
```

Serializace přes `object payload` je záměrná — `JsonSerializer.SerializeAsync<object>` serializuje podle skutečného runtime typu hodnoty, ne podle deklarovaného typu `object`.

using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Ardalis.Result;
using AVAIntegrationModeler.Contracts;
using AVAIntegrationModeler.Contracts.Dashboard;
using AVAIntegrationModeler.Contracts.DataModels;
using AVAIntegrationModeler.Contracts.DeploymentReviews;
using AVAIntegrationModeler.Contracts.Deployments;
using AVAIntegrationModeler.Contracts.DTO;
using AVAIntegrationModeler.Contracts.Scenarios;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Pathoschild.Http.Client;

namespace AVAIntegrationModeler.API.Client;

/// <summary>
/// Client Integration Modeler pro volání AVA Integration Modeler API.
/// </summary>
public class AVAIntegrationModelerApiClient : IAVAIntegrationModelerApiClient
{
  /// <summary>
  /// Název pojmenovaného HttpClienta s delším timeoutem, používaného pro hromadný import
  /// datových modelů z AVAPlace (viz <see cref="ImportAllDataModelsFromAvaPlace"/>).
  /// </summary>
  public const string BulkImportHttpClientName = "AVAIntegrationModelerApiClient.BulkImport";

  /// <summary>
  /// Http client
  /// </summary>
  private readonly HttpClient _httpClient;

  /// <summary>
  /// Továrna pro vytváření pojmenovaných HttpClientů (viz <see cref="BulkImportHttpClientName"/>).
  /// </summary>
  private readonly IHttpClientFactory _httpClientFactory;

  /// <summary>
  /// Logger
  /// </summary>
  private readonly ILogger<AVAIntegrationModelerApiClient> _logger;

  public AVAIntegrationModelerApiClient(
    HttpClient httpClient,
    IHttpClientFactory httpClientFactory,
    ILogger<AVAIntegrationModelerApiClient> logger)
  {
    _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
    _httpClientFactory = httpClientFactory ?? throw new ArgumentNullException(nameof(httpClientFactory));
    _logger = logger ?? throw new ArgumentNullException(nameof(logger));
  }

  /// <inheritdoc/>
  public async Task<DataModelListResponse> GetDataModels(Datasource datasource, CancellationToken cancellationToken)
  {
    if (!Enum.IsDefined(typeof(Datasource), datasource))
      throw new ArgumentOutOfRangeException(nameof(datasource));

    try
    {
      _logger.LogDebug($"GetDataModels starting. datasource={datasource}");

      var fluent = new FluentClient(_httpClient);

      // Execute with FluentClient and get deserialized result (keep using FluentClient)
      var response = await fluent
        .GetAsync("datamodels")
        .WithArgument("datasource", datasource)
        .WithCancellationToken(cancellationToken)
        .As<DataModelListResponse>();

      var count = response?.DataModels?.Count ?? 0;
      _logger.LogInformation($"GetDataModels completed. datasource={datasource} returned {count} items");

      return response ?? new DataModelListResponse();
    }
    catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
    {
      _logger.LogInformation($"{nameof(GetDataModels)} cancelled by token. datasource={datasource}");
      throw;
    }
    catch (HttpRequestException ex)
    {
      _logger.LogError(ex, $"HTTP error in {nameof(GetDataModels)}. datasource={datasource}");
      throw;
    }
    catch (JsonException ex)
    {
      _logger.LogError(ex, $"JSON deserialization error in {nameof(GetDataModels)}. datasource={datasource}");
      throw;
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, $"Unexpected error in {nameof(GetDataModels)}. datasource={datasource}");
      throw;
    }
  }

  /// <inheritdoc/>
  public async Task<ScenarioDTO> GetScenario(Datasource datasource, Guid scenarioId, CancellationToken cancellationToken)
  {
    if (!Enum.IsDefined(typeof(Datasource), datasource))
      throw new ArgumentOutOfRangeException(nameof(datasource));

    try
    {
      _logger.LogDebug($"GetDataModels starting. datasource={datasource}");

      var fluent = new FluentClient(_httpClient);

      // Execute with FluentClient and get deserialized result (keep using FluentClient)
      var response = await fluent
        .GetAsync($"scenarios/{datasource}/{scenarioId}")
        //.WithArgument("datasource", datasource)
        //.WithArgument("scenarioId", scenarioId)
        .WithCancellationToken(cancellationToken)
        .As<ScenarioDTO>();

      return response ?? new ScenarioDTO();
    }
    catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
    {
      _logger.LogInformation($"{nameof(GetScenario)} cancelled by token. datasource={datasource} scenarioId={scenarioId}");
      throw;
    }
    catch (HttpRequestException ex)
    {
      _logger.LogError(ex, $"HTTP error in {nameof(GetScenario)}. datasource={datasource} scenarioId={scenarioId}");
      throw;
    }
    catch (JsonException ex)
    {
      _logger.LogError(ex, $"JSON deserialization error in {nameof(GetScenario)}. datasource={datasource} scenarioId={scenarioId}");
      throw;
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, $"Unexpected error in {nameof(GetScenario)}. datasource={datasource} scenarioId={scenarioId}");
      throw;
    }
  }
  
  /// <inheritdoc/>
  public async Task<ScenarioDTO> GetScenario(Datasource datasource, string scenarioCode, CancellationToken cancellationToken)
  {
    if (!Enum.IsDefined(typeof(Datasource), datasource))
      throw new ArgumentOutOfRangeException(nameof(datasource));

    try
    {
      _logger.LogDebug($"GetDataModels starting. datasource={datasource}");

      var fluent = new FluentClient(_httpClient);

      // Execute with FluentClient and get deserialized result (keep using FluentClient)
      var response = await fluent
        .GetAsync($"scenarios/{datasource}/{scenarioCode}")
        //.WithArgument("datasource", datasource)
        //.WithArgument("scenarioId", scenarioId)
        .WithCancellationToken(cancellationToken)
        .As<ScenarioDTO>();

      return response ?? new ScenarioDTO();
    }
    catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
    {
      _logger.LogInformation($"{nameof(GetScenario)} cancelled by token. datasource={datasource} scenarioCode={scenarioCode}");
      throw;
    }
    catch (HttpRequestException ex)
    {
      _logger.LogError(ex, $"HTTP error in {nameof(GetScenario)}. datasource={datasource} scenarioCode={scenarioCode}");
      throw;
    }
    catch (JsonException ex)
    {
      _logger.LogError(ex, $"JSON deserialization error in {nameof(GetScenario)}. datasource={datasource} scenarioCode={scenarioCode}");
      throw;
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, $"Unexpected error in {nameof(GetScenario)}. datasource={datasource} scenarioCode={scenarioCode}");
      throw;
    }
  }

  /// <inheritdoc/>
  public async Task<ScenarioListResponse> GetScenarios(Datasource datasource, CancellationToken cancellationToken)
  {
    if (!Enum.IsDefined(typeof(Datasource), datasource))
      throw new ArgumentOutOfRangeException(nameof(datasource));

    try
    {
      _logger.LogDebug($"{nameof(GetScenarios)} starting. datasource={datasource}");

      var fluent = new FluentClient(_httpClient);

      // Execute with FluentClient and get deserialized result (keep using FluentClient)
      var response = await fluent
        .GetAsync("scenarios")
        .WithArgument("datasource", datasource)
        .WithCancellationToken(cancellationToken)
        .As<ScenarioListResponse>();

      var count = response?.Scenarios?.Count ?? 0;
      _logger.LogInformation($"{nameof(GetScenarios)} completed. datasource={datasource} returned {count} items");

      return response ?? new ScenarioListResponse();
    }
    catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
    {
      _logger.LogInformation($"{nameof(GetScenarios)} cancelled by token. datasource={datasource}");
      throw;
    }
    catch (HttpRequestException ex)
    {
      _logger.LogError(ex, $"HTTP error in {nameof(GetScenarios)}. datasource={datasource}");
      throw;
    }
    catch (JsonException ex)
    {
      _logger.LogError(ex, $"JSON deserialization error in {nameof(GetScenarios)}. datasource={datasource}");
      throw;
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, $"Unexpected error in {nameof(GetScenarios)}. datasource={datasource}");
      throw;
    }
  }

  /// <inheritdoc/>
  public async Task<FeatureListResponse> GetFeatures(Datasource datasource, CancellationToken cancellationToken)
  {
    if (!Enum.IsDefined(typeof(Datasource), datasource))
      throw new ArgumentOutOfRangeException(nameof(datasource));

    try
    {
      _logger.LogDebug($"{nameof(GetFeatures)} starting. datasource={datasource}");

      var fluent = new FluentClient(_httpClient);

      // Execute with FluentClient and get deserialized result (keep using FluentClient)
      var response = await fluent
        .GetAsync("features")
        .WithArgument("datasource", datasource)
        .WithCancellationToken(cancellationToken)
        .As<FeatureListResponse>();

      var count = response?.Features?.Count ?? 0;
      _logger.LogInformation($"{nameof(GetFeatures)} completed. datasource={datasource} returned {count} items");

      return response ?? new FeatureListResponse();
    }
    catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
    {
      _logger.LogInformation($"{nameof(GetFeatures)} cancelled by token. datasource={datasource}");
      throw;
    }
    catch (HttpRequestException ex)
    {
      _logger.LogError(ex, $"HTTP error in {nameof(GetFeatures)}. datasource={datasource}");
      throw;
    }
    catch (JsonException ex)
    {
      _logger.LogError(ex, $"JSON deserialization error in {nameof(GetFeatures)}. datasource={datasource}");
      throw;
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, $"Unexpected error in {nameof(GetFeatures)}. datasource={datasource}");
      throw;
    }
  }

  /// <inheritdoc/>
  public async Task<Result<Guid>> CreateScenario(Datasource datasource, ScenarioDTO scenario, CancellationToken cancellationToken)
  {
    var requestbody = new
    {
      Datasource = datasource,
      Scenario = scenario
    };
    if (!Enum.IsDefined(typeof(Datasource), datasource))
      return Result<Guid>.Invalid(new ValidationError(nameof(datasource), "Neplatný datasource."));
    
    if (scenario is null)
      return Result<Guid>.Invalid(new ValidationError(nameof(scenario), "Scenario nesmí být null."));

    _logger.LogDebug($"{nameof(CreateScenario)} starting. datasource={datasource}, scenarioCode={scenario.Code}");

    var fluent = new FluentClient(_httpClient);

    var result = await fluent
      .PostAsync("scenarios")
      .WithBody(requestbody)
      .WithCancellationToken(cancellationToken)
      .AsResult<Guid>(); // ← Použití nové extension metody

    if (result.IsSuccess)
      _logger.LogInformation($"{nameof(CreateScenario)} completed. datasource={datasource}, scenarioId={result.Value}");
    else
      _logger.LogWarning($"{nameof(CreateScenario)} failed. datasource={datasource}, status={result.Status}");

    return result;
  }

  /// <inheritdoc/>
  public async Task<Result<ScenarioDTO>> UpdateScenario(Datasource datasource, ScenarioDTO scenario, CancellationToken cancellationToken)
  {
    if (!Enum.IsDefined(typeof(Datasource), datasource))
      return Result<ScenarioDTO>.Invalid(new ValidationError(nameof(datasource), "Neplatný datasource."));
    
    if (scenario is null)
      return Result<ScenarioDTO>.Invalid(new ValidationError(nameof(scenario), "Scenario nesmí být null."));

    _logger.LogDebug($"{nameof(UpdateScenario)} starting. datasource={datasource}, scenarioId={scenario.Id}");

    var fluent = new FluentClient(_httpClient);
    var requestBody = new
    {
      ScenarioCode = scenario.Code,
      Datasource = datasource,
      Scenario = scenario
    };
    // volám update scénáře podle jeho kódu, protože DataService zatím nemá Identifikátory
    var result = await fluent
      .PutAsync($"scenarios/{datasource}/{scenario.Code}")
      .WithBody(requestBody)
      .WithCancellationToken(cancellationToken)
      .AsResult<ScenarioDTO>(); // ← Použití nové extension metody

    if (result.IsSuccess)
      _logger.LogInformation($"{nameof(UpdateScenario)} completed. datasource={datasource}, scenarioId={scenario.Id}");
    else
      _logger.LogWarning($"{nameof(UpdateScenario)} failed. datasource={datasource}, status={result.Status}");

    return result;
  }

  public async Task<Result> DeleteScenario(Datasource datasource, string scenarioCode, CancellationToken ct)
  {
    _logger.LogDebug($"{nameof(DeleteScenario)} starting. datasource={datasource}, scenarioCode={scenarioCode}");

    var fluent = new FluentClient(_httpClient);

    var result = await fluent
      .DeleteAsync($"scenarios/{datasource}/{Uri.EscapeDataString(scenarioCode)}")
      .WithCancellationToken(ct)
      .AsResult<object>();

    return result.IsSuccess ? Result.NoContent() : Result.Error(string.Join("; ", result.Errors));
  }

  /// <inheritdoc/>
  public async Task<DataModelDTO> GetDataModel(Datasource datasource, Guid dataModelId, CancellationToken cancellationToken)
  {
    _logger.LogDebug($"{nameof(GetDataModel)} starting. datasource={datasource}, dataModelId={dataModelId}");
    var fluent = new FluentClient(_httpClient);
    var response = await fluent
      .GetAsync($"datamodels/{datasource}/{dataModelId}")
      .WithCancellationToken(cancellationToken)
      .As<DataModelDTO>();
    return response ?? new DataModelDTO();
  }

  /// <inheritdoc/>
  public async Task<Result<Guid>> CreateDataModel(Datasource datasource, DataModelDTO dataModel, CancellationToken cancellationToken)
  {
    if (dataModel is null)
      return Result<Guid>.Invalid(new ValidationError(nameof(dataModel), "DataModel nesmí být null."));

    _logger.LogDebug($"{nameof(CreateDataModel)} starting. datasource={datasource}, code={dataModel.Code}");
    var fluent = new FluentClient(_httpClient);
    var result = await fluent
      .PostAsync("datamodels")
      .WithBody(new { Datasource = datasource, DataModel = dataModel })
      .WithCancellationToken(cancellationToken)
      .AsResult<Guid>();

    if (result.IsSuccess)
      _logger.LogInformation($"{nameof(CreateDataModel)} completed. dataModelId={result.Value}");
    else
      _logger.LogWarning($"{nameof(CreateDataModel)} failed. status={result.Status}");

    return result;
  }

  /// <inheritdoc/>
  public async Task<Result<DataModelDTO>> UpdateDataModel(Datasource datasource, DataModelDTO dataModel, CancellationToken cancellationToken)
  {
    if (dataModel is null)
      return Result<DataModelDTO>.Invalid(new ValidationError(nameof(dataModel), "DataModel nesmí být null."));

    _logger.LogDebug($"{nameof(UpdateDataModel)} starting. datasource={datasource}, dataModelId={dataModel.Id}");
    var fluent = new FluentClient(_httpClient);
    // Endpoint vrací UpdateDataModelResponse { DataModel = dto } — musíme přečíst wrapper a rozbalit.
    var rawResult = await fluent
      .PutAsync($"datamodels/{datasource}/{dataModel.Id}")
      .WithBody(new { Datasource = datasource, DataModelId = dataModel.Id, DataModel = dataModel })
      .WithCancellationToken(cancellationToken)
      .AsResult<UpdateDataModelResponse>();

    if (rawResult.IsSuccess)
    {
      _logger.LogInformation($"{nameof(UpdateDataModel)} completed. dataModelId={dataModel.Id}");
      return Result<DataModelDTO>.Success(rawResult.Value.DataModel);
    }

    _logger.LogWarning($"{nameof(UpdateDataModel)} failed. status={rawResult.Status}");
    return rawResult.Status switch
    {
      ResultStatus.NotFound => Result<DataModelDTO>.NotFound(),
      ResultStatus.Invalid => Result<DataModelDTO>.Invalid(rawResult.ValidationErrors),
      ResultStatus.Conflict => Result<DataModelDTO>.Conflict(string.Join("; ", rawResult.Errors)),
      _ => Result<DataModelDTO>.Error(string.Join("; ", rawResult.Errors))
    };
  }

  /// <inheritdoc/>
  public async Task<byte[]> ExportDataModels(Datasource datasource, List<Guid> modelIds, CancellationToken cancellationToken)
  {
    _logger.LogDebug($"{nameof(ExportDataModels)} starting. datasource={datasource}, count={modelIds?.Count}");
    var response = await _httpClient.PostAsJsonAsync(
      "datamodels/export",
      new { Datasource = datasource, ModelIds = modelIds },
      cancellationToken);
    response.EnsureSuccessStatusCode();
    return await response.Content.ReadAsByteArrayAsync(cancellationToken);
  }

  /// <inheritdoc/>
  public async Task<Result> DeleteDataModel(Datasource datasource, Guid dataModelId, CancellationToken cancellationToken)
  {
    _logger.LogDebug($"{nameof(DeleteDataModel)} starting. datasource={datasource}, dataModelId={dataModelId}");
    var fluent = new FluentClient(_httpClient);
    var result = await fluent
      .DeleteAsync($"datamodels/{datasource}/{dataModelId}")
      .WithCancellationToken(cancellationToken)
      .AsResult<object>();

    return result.IsSuccess ? Result.NoContent() : Result.Error(string.Join("; ", result.Errors));
  }

  /// <inheritdoc/>
  public async Task<Result<DeleteAllDataModelsResponse>> DeleteAllDataModels(CancellationToken cancellationToken)
  {
    _logger.LogDebug($"{nameof(DeleteAllDataModels)} starting.");
    var fluent = new FluentClient(_httpClient);
    var result = await fluent
      .DeleteAsync("datamodels/all")
      .WithCancellationToken(cancellationToken)
      .AsResult<DeleteAllDataModelsResponse>();

    if (result.IsSuccess)
      _logger.LogInformation($"{nameof(DeleteAllDataModels)} completed. deletedModels={result.Value.DeletedModelsCount}, deletedRecords={result.Value.DeletedRecordsCount}");
    else
      _logger.LogWarning($"{nameof(DeleteAllDataModels)} failed. status={result.Status}");

    return result;
  }

  /// <inheritdoc/>
  public async Task<DataModelRecordListResponse> GetDataModelRecords(Datasource datasource, Guid? modelId, CancellationToken cancellationToken)
  {
    _logger.LogDebug($"{nameof(GetDataModelRecords)} starting. datasource={datasource}, modelId={modelId}");
    var fluent = new FluentClient(_httpClient);
    var request = fluent.GetAsync("datamodelrecords").WithArgument("datasource", datasource);
    if (modelId.HasValue) request = request.WithArgument("modelId", modelId.Value);
    var response = await request.WithCancellationToken(cancellationToken).As<DataModelRecordListResponse>();
    return response ?? new DataModelRecordListResponse();
  }

  /// <inheritdoc/>
  public async Task<DataModelRecordDTO> GetDataModelRecord(Datasource datasource, Guid recordId, CancellationToken cancellationToken)
  {
    _logger.LogDebug($"{nameof(GetDataModelRecord)} starting. datasource={datasource}, recordId={recordId}");
    var fluent = new FluentClient(_httpClient);
    var response = await fluent
      .GetAsync($"datamodelrecords/{datasource}/{recordId}/detail")
      .WithCancellationToken(cancellationToken)
      .As<DataModelRecordDTO>();
    return response ?? new DataModelRecordDTO();
  }

  /// <inheritdoc/>
  public async Task<Result<Guid>> CreateDataModelRecord(Datasource datasource, DataModelRecordDTO record, CancellationToken cancellationToken)
  {
    if (record is null)
      return Result<Guid>.Invalid(new ValidationError(nameof(record), "Record nesmí být null."));
    _logger.LogDebug($"{nameof(CreateDataModelRecord)} starting. datasource={datasource}");
    var fluent = new FluentClient(_httpClient);
    var result = await fluent
      .PostAsync("datamodelrecords")
      .WithBody(new { Datasource = datasource, Record = record })
      .WithCancellationToken(cancellationToken)
      .AsResult<Guid>();
    return result;
  }

  /// <inheritdoc/>
  public async Task<Result<Guid>> UpdateDataModelRecord(Datasource datasource, DataModelRecordDTO record, CancellationToken cancellationToken)
  {
    if (record is null)
      return Result<Guid>.Invalid(new ValidationError(nameof(record), "Record nesmí být null."));
    _logger.LogDebug($"{nameof(UpdateDataModelRecord)} starting. datasource={datasource}, recordId={record.Id}");
    var fluent = new FluentClient(_httpClient);
    var result = await fluent
      .PutAsync($"datamodelrecords/{datasource}/{record.Id}")
      .WithBody(new { Datasource = datasource, RecordId = record.Id, Record = record })
      .WithCancellationToken(cancellationToken)
      .AsResult<Guid>();
    return result;
  }

  /// <inheritdoc/>
  public async Task<byte[]> ExportDataModelRecords(Datasource datasource, List<Guid> recordIds, CancellationToken cancellationToken)
  {
    _logger.LogDebug($"{nameof(ExportDataModelRecords)} starting. datasource={datasource}, count={recordIds?.Count}");
    var response = await _httpClient.PostAsJsonAsync(
      "datamodelrecords/export",
      new { Datasource = datasource, RecordIds = recordIds },
      cancellationToken);
    response.EnsureSuccessStatusCode();
    return await response.Content.ReadAsByteArrayAsync(cancellationToken);
  }

  /// <inheritdoc/>
  public async Task<(byte[] Content, string FileName)> ExportDataModelRecordsToXls(
    Datasource datasource, Guid modelId, CancellationToken cancellationToken)
  {
    _logger.LogDebug($"{nameof(ExportDataModelRecordsToXls)} starting. datasource={datasource}, modelId={modelId}");
    var response = await _httpClient.GetAsync(
      $"datamodelrecords/export-xls?datasource={datasource}&modelId={modelId}",
      cancellationToken);
    response.EnsureSuccessStatusCode();
    var content = await response.Content.ReadAsByteArrayAsync(cancellationToken);
    var fileName = response.Content.Headers.ContentDisposition?.FileNameStar
      ?? response.Content.Headers.ContentDisposition?.FileName
      ?? $"records-{modelId}-{DateTime.UtcNow:yyyy-MM-dd}.xlsx";
    return (content, fileName);
  }

  /// <inheritdoc/>
  public async Task<Result<ImportDataModelRecordsXlsResult>> ImportDataModelRecordsFromXls(
    Datasource datasource, Guid modelId, byte[] fileContent, string fileName, CancellationToken cancellationToken)
  {
    _logger.LogDebug($"{nameof(ImportDataModelRecordsFromXls)} starting. datasource={datasource}, modelId={modelId}");
    using var form = new MultipartFormDataContent();
    form.Add(new StringContent(datasource.ToString()), "Datasource");
    form.Add(new StringContent(modelId.ToString()), "ModelId");
    using var fileBytes = new ByteArrayContent(fileContent);
    fileBytes.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(
      "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
    form.Add(fileBytes, "File", fileName);
    var response = await _httpClient.PostAsync("datamodelrecords/import-xls", form, cancellationToken);
    if (!response.IsSuccessStatusCode)
      return Result<ImportDataModelRecordsXlsResult>.Error("Import selhal. Kód chyby: " + (int)response.StatusCode);
    var json = await response.Content.ReadAsStringAsync(cancellationToken);
    var result = JsonConvert.DeserializeObject<ImportDataModelRecordsXlsResult>(json);
    return result is not null
      ? Result<ImportDataModelRecordsXlsResult>.Success(result)
      : Result<ImportDataModelRecordsXlsResult>.Error("Nepodařilo se deserializovat odpověď.");
  }

  /// <inheritdoc/>
  public async Task<Result> DeleteDataModelRecord(Datasource datasource, Guid recordId, CancellationToken cancellationToken)
  {
    _logger.LogDebug($"{nameof(DeleteDataModelRecord)} starting. datasource={datasource}, recordId={recordId}");
    var fluent = new FluentClient(_httpClient);
    var result = await fluent
      .DeleteAsync($"datamodelrecords/{datasource}/{recordId}")
      .WithCancellationToken(cancellationToken)
      .AsResult<object>();
    return result.IsSuccess ? Result.NoContent() : Result.Error(string.Join("; ", result.Errors));
  }

  /// <inheritdoc/>
  public async Task<Result<Guid>> ImportDataModelFromAvaPlace(Guid avaPlaceModelId, CancellationToken cancellationToken)
  {
    if (avaPlaceModelId == Guid.Empty)
      return Result<Guid>.Invalid(new ValidationError(nameof(avaPlaceModelId), "AvaPlaceModelId nesmí být prázdný."));

    _logger.LogDebug($"{nameof(ImportDataModelFromAvaPlace)} starting. avaPlaceModelId={avaPlaceModelId}");
    var fluent = new FluentClient(_httpClient);
    var result = await fluent
      .PostAsync(ImportDataModelFromAvaPlaceRequest.Route)
      .WithBody(new { AvaPlaceModelId = avaPlaceModelId })
      .WithCancellationToken(cancellationToken)
      .AsResult<Guid>();

    if (result.IsSuccess)
      _logger.LogInformation($"{nameof(ImportDataModelFromAvaPlace)} completed. avaPlaceModelId={avaPlaceModelId}, localModelId={result.Value}");
    else
      _logger.LogWarning($"{nameof(ImportDataModelFromAvaPlace)} failed. avaPlaceModelId={avaPlaceModelId}, status={result.Status}");

    return result;
  }

  /// <inheritdoc/>
  public async Task<Result<ImportAllDataModelsFromAvaPlaceResponse>> ImportAllDataModelsFromAvaPlace(CancellationToken cancellationToken)
  {
    _logger.LogDebug($"{nameof(ImportAllDataModelsFromAvaPlace)} starting.");
    // Vlastní HttpClient s delším timeoutem — import velkého počtu modelů z AVAPlace
    // může trvat výrazně déle než běžný timeout ostatních volání API.
    var bulkImportHttpClient = _httpClientFactory.CreateClient(BulkImportHttpClientName);
    var fluent = new FluentClient(bulkImportHttpClient);
    var result = await fluent
      .PostAsync(ImportAllDataModelsFromAvaPlaceRequest.Route)
      .WithBody(new { })
      .WithCancellationToken(cancellationToken)
      .AsResult<ImportAllDataModelsFromAvaPlaceResponse>();

    if (result.IsSuccess)
      _logger.LogInformation($"{nameof(ImportAllDataModelsFromAvaPlace)} completed. success={result.Value.SuccessCount}, failed={result.Value.FailedCount}");
    else
      _logger.LogWarning($"{nameof(ImportAllDataModelsFromAvaPlace)} failed. status={result.Status}");

    return result;
  }

  /// <inheritdoc/>
  public async Task<Contracts.Areas.AreaListResponse> GetAreas(Datasource datasource, CancellationToken cancellationToken)
  {
    _logger.LogDebug($"{nameof(GetAreas)} starting. datasource={datasource}");
    var fluent = new FluentClient(_httpClient);
    var response = await fluent
      .GetAsync("areas")
      .WithArgument("datasource", datasource)
      .WithCancellationToken(cancellationToken)
      .As<Contracts.Areas.AreaListResponse>();
    return response ?? new Contracts.Areas.AreaListResponse();
  }

  /// <inheritdoc/>
  public async Task<AreaDTO> GetArea(Datasource datasource, Guid areaId, CancellationToken cancellationToken)
  {
    _logger.LogDebug($"{nameof(GetArea)} starting. datasource={datasource}, areaId={areaId}");
    var fluent = new FluentClient(_httpClient);
    var response = await fluent
      .GetAsync($"areas/by-id/{datasource}/{areaId}")
      .WithCancellationToken(cancellationToken)
      .As<AreaDTO>();
    return response ?? new AreaDTO();
  }

  /// <inheritdoc/>
  public async Task<AreaDTO> GetArea(Datasource datasource, string areaCode, CancellationToken cancellationToken)
  {
    _logger.LogDebug($"{nameof(GetArea)} starting. datasource={datasource}, areaCode={areaCode}");
    var fluent = new FluentClient(_httpClient);
    var response = await fluent
      .GetAsync($"areas/{datasource}/{Uri.EscapeDataString(areaCode)}")
      .WithCancellationToken(cancellationToken)
      .As<AreaDTO>();
    return response ?? new AreaDTO();
  }

  /// <inheritdoc/>
  public async Task<Result<Guid>> CreateArea(Datasource datasource, AreaDTO area, CancellationToken cancellationToken)
  {
    if (area is null)
      return Result<Guid>.Invalid(new ValidationError(nameof(area), "Oblast nesmí být null."));
    _logger.LogDebug($"{nameof(CreateArea)} starting. datasource={datasource}");
    var fluent = new FluentClient(_httpClient);
    var result = await fluent
      .PostAsync("areas")
      .WithBody(new { Datasource = datasource, Area = area })
      .WithCancellationToken(cancellationToken)
      .AsResult<Guid>();
    return result;
  }

  /// <inheritdoc/>
  public async Task<Result<AreaDTO>> UpdateArea(Datasource datasource, AreaDTO area, CancellationToken cancellationToken)
  {
    if (area is null)
      return Result<AreaDTO>.Invalid(new ValidationError(nameof(area), "Oblast nesmí být null."));
    _logger.LogDebug($"{nameof(UpdateArea)} starting. datasource={datasource}, areaCode={area.Code}");
    var fluent = new FluentClient(_httpClient);
    var result = await fluent
      .PutAsync($"areas/{datasource}/{Uri.EscapeDataString(area.Code)}")
      .WithBody(new { Datasource = datasource, AreaCode = area.Code, Area = area })
      .WithCancellationToken(cancellationToken)
      .AsResult<AreaDTO>();
    return result;
  }

  /// <inheritdoc/>
  public async Task<Result> DeleteArea(Datasource datasource, string areaCode, CancellationToken cancellationToken)
  {
    _logger.LogDebug($"{nameof(DeleteArea)} starting. datasource={datasource}, areaCode={areaCode}");
    var fluent = new FluentClient(_httpClient);
    var result = await fluent
      .DeleteAsync($"areas/{datasource}/{Uri.EscapeDataString(areaCode)}")
      .WithCancellationToken(cancellationToken)
      .AsResult<object>();
    return result.IsSuccess ? Result.NoContent() : Result.Error(string.Join("; ", result.Errors));
  }

  /// <inheritdoc/>
  public async Task<Result> SaveAreaMap(Guid areaId, string diagramJson, CancellationToken cancellationToken)
  {
    _logger.LogDebug($"{nameof(SaveAreaMap)} starting. areaId={areaId}");
    var fluent = new FluentClient(_httpClient);
    var result = await fluent
      .PutAsync($"areas/{areaId}/map")
      .WithBody(new { AreaId = areaId, DiagramJson = diagramJson })
      .WithCancellationToken(cancellationToken)
      .AsResult<object>();
    return result.IsSuccess ? Result.NoContent() : Result.Error(string.Join("; ", result.Errors));
  }

  /// <inheritdoc/>
  public async Task<DeploymentListResponse> GetDeployments(CancellationToken cancellationToken)
  {
    _logger.LogDebug($"{nameof(GetDeployments)} starting.");
    var fluent = new FluentClient(_httpClient);
    var response = await fluent
      .GetAsync("deployments")
      .WithCancellationToken(cancellationToken)
      .As<DeploymentListResponse>();
    return response ?? new DeploymentListResponse();
  }

  /// <inheritdoc/>
  public async Task<DeploymentListResponse> GetRecentDeployments(int count = 5, CancellationToken cancellationToken = default)
  {
    _logger.LogDebug($"{nameof(GetRecentDeployments)} starting. count={count}");
    var fluent = new FluentClient(_httpClient);
    var response = await fluent
      .GetAsync("deployments/recent")
      .WithArguments(new { count })
      .WithCancellationToken(cancellationToken)
      .As<DeploymentListResponse>();
    return response ?? new DeploymentListResponse();
  }

  /// <inheritdoc/>
  public async Task<DeploymentDTO> GetDeployment(Guid id, CancellationToken cancellationToken)
  {
    _logger.LogDebug($"{nameof(GetDeployment)} starting. id={id}");
    var fluent = new FluentClient(_httpClient);
    var response = await fluent
      .GetAsync($"deployments/by-id/{id}")
      .WithCancellationToken(cancellationToken)
      .As<DeploymentDTO>();
    return response ?? new DeploymentDTO();
  }

  /// <inheritdoc/>
  public async Task<DeploymentDTO> GetDeployment(string code, CancellationToken cancellationToken)
  {
    _logger.LogDebug($"{nameof(GetDeployment)} starting. code={code}");
    var fluent = new FluentClient(_httpClient);
    var response = await fluent
      .GetAsync($"deployments/{Uri.EscapeDataString(code)}")
      .WithCancellationToken(cancellationToken)
      .As<DeploymentDTO>();
    return response ?? new DeploymentDTO();
  }

  /// <inheritdoc/>
  public async Task<Result<Guid>> CreateDeployment(DeploymentDTO deployment, CancellationToken cancellationToken)
  {
    if (deployment is null)
      return Result<Guid>.Invalid(new ValidationError(nameof(deployment), "Nasazení nesmí být null."));
    _logger.LogDebug($"{nameof(CreateDeployment)} starting. code={deployment.Code}");
    var fluent = new FluentClient(_httpClient);
    var result = await fluent
      .PostAsync("deployments")
      .WithBody(new { Deployment = deployment })
      .WithCancellationToken(cancellationToken)
      .AsResult<Guid>();
    return result;
  }

  /// <inheritdoc/>
  public async Task<Result<DeploymentDTO>> UpdateDeployment(DeploymentDTO deployment, CancellationToken cancellationToken)
  {
    if (deployment is null)
      return Result<DeploymentDTO>.Invalid(new ValidationError(nameof(deployment), "Nasazení nesmí být null."));
    _logger.LogDebug($"{nameof(UpdateDeployment)} starting. id={deployment.Id}");
    var fluent = new FluentClient(_httpClient);
    var result = await fluent
      .PutAsync($"deployments/{Uri.EscapeDataString(deployment.Code)}")
      .WithBody(new { DeploymentCode = deployment.Code, Deployment = deployment })
      .WithCancellationToken(cancellationToken)
      .AsResult<DeploymentDTO>();
    return result;
  }

  /// <inheritdoc/>
  public async Task<Result> DeleteDeployment(string code, CancellationToken cancellationToken)
  {
    _logger.LogDebug($"{nameof(DeleteDeployment)} starting. code={code}");
    var fluent = new FluentClient(_httpClient);
    var result = await fluent
      .DeleteAsync($"deployments/{Uri.EscapeDataString(code)}")
      .WithCancellationToken(cancellationToken)
      .AsResult<object>();
    return result.IsSuccess ? Result.NoContent() : Result.Error(string.Join("; ", result.Errors));
  }

  /// <inheritdoc/>
  public async Task<Result<DeploymentDTO>> CompleteDeploymentDevelopment(string deploymentCode, CancellationToken cancellationToken)
  {
    _logger.LogDebug($"{nameof(CompleteDeploymentDevelopment)} starting. deploymentCode={deploymentCode}");
    var fluent = new FluentClient(_httpClient);
    var result = await fluent
      .PostAsync($"deployments/{Uri.EscapeDataString(deploymentCode)}/complete-development")
      .WithBody(new { DeploymentCode = deploymentCode })
      .WithCancellationToken(cancellationToken)
      .AsResult<DeploymentDTO>();
    return result;
  }

  /// <inheritdoc/>
  public async Task<byte[]> ExportDeployment(string deploymentCode, CancellationToken cancellationToken)
  {
    _logger.LogDebug($"{nameof(ExportDeployment)} starting. deploymentCode={deploymentCode}");
    var response = await _httpClient.PostAsJsonAsync(
      $"deployments/{Uri.EscapeDataString(deploymentCode)}/export",
      new { },
      cancellationToken);
    response.EnsureSuccessStatusCode();
    return await response.Content.ReadAsByteArrayAsync(cancellationToken);
  }

  /// <inheritdoc/>
  public async Task<byte[]> ExportDeploymentDocumentation(string deploymentCode, int months = 12, CancellationToken cancellationToken = default)
  {
    _logger.LogDebug($"{nameof(ExportDeploymentDocumentation)} starting. deploymentCode={deploymentCode}, months={months}");
    var response = await _httpClient.GetAsync(
      $"deployments/{Uri.EscapeDataString(deploymentCode)}/export-documentation?months={months}",
      cancellationToken);
    response.EnsureSuccessStatusCode();
    return await response.Content.ReadAsByteArrayAsync(cancellationToken);
  }

  /// <inheritdoc/>
  public async Task<Result<UploadDeploymentToAvaPlaceResult>> UploadDeploymentToAvaPlace(
    string deploymentCode, CancellationToken cancellationToken)
  {
    _logger.LogDebug($"{nameof(UploadDeploymentToAvaPlace)} starting. deploymentCode={deploymentCode}");
    var response = await _httpClient.PostAsJsonAsync(
      $"deployments/{Uri.EscapeDataString(deploymentCode)}/upload-to-avaplace",
      new { },
      cancellationToken);

    if (!response.IsSuccessStatusCode)
    {
      var body = await response.Content.ReadAsStringAsync(cancellationToken);
      return Result.Error($"Nahrání do AVAPlace selhalo: {(int)response.StatusCode} {response.ReasonPhrase} — {body}");
    }

    var json = await response.Content.ReadAsStringAsync(cancellationToken);
    var result = JsonConvert.DeserializeObject<UploadDeploymentToAvaPlaceResult>(json);
    return result is not null ? result : Result.Error("Server nevrátil platnou odpověď.");
  }

  /// <inheritdoc/>
  public async Task<Result<DeploymentDTO>> ChangeDeploymentStatus(string deploymentCode, ChangeDeploymentStatusDTO change, CancellationToken cancellationToken)
  {
    if (change is null)
      return Result<DeploymentDTO>.Invalid(new ValidationError(nameof(change), "Změna stavu nesmí být null."));
    _logger.LogDebug($"{nameof(ChangeDeploymentStatus)} starting. deploymentCode={deploymentCode}, status={change.Status}");
    var response = await _httpClient.PutAsJsonAsync(
      $"deployments/{Uri.EscapeDataString(deploymentCode)}/status",
      new { change.Status, change.Note, change.ChangedBy },
      cancellationToken);
    return await ReadReviewResultAsync<DeploymentDTO>(response, cancellationToken);
  }

  /// <inheritdoc/>
  public async Task<List<DeploymentStatusChangeDTO>> GetDeploymentStatusHistory(string deploymentCode, CancellationToken cancellationToken)
  {
    _logger.LogDebug($"{nameof(GetDeploymentStatusHistory)} starting. deploymentCode={deploymentCode}");
    var response = await _httpClient.GetAsync($"deployments/{Uri.EscapeDataString(deploymentCode)}/status-history", cancellationToken);
    if (response.StatusCode == HttpStatusCode.NotFound)
      return [];
    response.EnsureSuccessStatusCode();
    var json = await response.Content.ReadAsStringAsync(cancellationToken);
    return JsonConvert.DeserializeObject<DeploymentStatusHistoryResponse>(json)?.Changes ?? [];
  }
  /// <inheritdoc/>
  public async Task<List<DeploymentReviewDTO>> GetDeploymentReviews(string deploymentCode, CancellationToken cancellationToken)
  {
    _logger.LogDebug($"{nameof(GetDeploymentReviews)} starting. deploymentCode={deploymentCode}");
    var response = await _httpClient.GetAsync($"deployments/{Uri.EscapeDataString(deploymentCode)}/reviews", cancellationToken);
    if (response.StatusCode == HttpStatusCode.NotFound)
      return [];
    response.EnsureSuccessStatusCode();
    var json = await response.Content.ReadAsStringAsync(cancellationToken);
    return JsonConvert.DeserializeObject<DeploymentReviewListResponse>(json)?.Reviews ?? [];
  }

  /// <inheritdoc/>
  public async Task<DeploymentReviewDTO?> GetLatestDeploymentReview(string deploymentCode, CancellationToken cancellationToken)
  {
    _logger.LogDebug($"{nameof(GetLatestDeploymentReview)} starting. deploymentCode={deploymentCode}");
    var response = await _httpClient.GetAsync($"deployments/{Uri.EscapeDataString(deploymentCode)}/reviews/latest", cancellationToken);
    if (response.StatusCode == HttpStatusCode.NotFound)
      return null;
    response.EnsureSuccessStatusCode();
    var json = await response.Content.ReadAsStringAsync(cancellationToken);
    return JsonConvert.DeserializeObject<DeploymentReviewDTO>(json);
  }

  /// <inheritdoc/>
  public async Task<Result<DeploymentReviewDTO>> CreateDeploymentReview(string deploymentCode, DeploymentReviewDTO review, CancellationToken cancellationToken)
  {
    if (review is null)
      return Result<DeploymentReviewDTO>.Invalid(new ValidationError(nameof(review), "Zhodnocení nesmí být null."));
    _logger.LogDebug($"{nameof(CreateDeploymentReview)} starting. deploymentCode={deploymentCode}");
    var response = await _httpClient.PostAsJsonAsync(
      $"deployments/{Uri.EscapeDataString(deploymentCode)}/reviews",
      new { Review = review },
      cancellationToken);
    return await ReadReviewResultAsync<DeploymentReviewDTO>(response, cancellationToken);
  }

  /// <inheritdoc/>
  public async Task<Result<DeploymentReviewFindingDTO>> UpdateDeploymentReviewFinding(
    string deploymentCode, Guid reviewId, Guid findingId, UpdateDeploymentReviewFindingDTO update, CancellationToken cancellationToken)
  {
    if (update is null)
      return Result<DeploymentReviewFindingDTO>.Invalid(new ValidationError(nameof(update), "Změna nesmí být null."));
    _logger.LogDebug($"{nameof(UpdateDeploymentReviewFinding)} starting. deploymentCode={deploymentCode}, findingId={findingId}");
    var response = await _httpClient.PutAsJsonAsync(
      $"deployments/{Uri.EscapeDataString(deploymentCode)}/reviews/{reviewId}/findings/{findingId}",
      new { update.Status, update.ResolutionNote },
      cancellationToken);
    return await ReadReviewResultAsync<DeploymentReviewFindingDTO>(response, cancellationToken);
  }

  /// <summary>
  /// Převede HTTP odpověď endpointů zhodnocení na <see cref="Result{T}"/>.
  /// </summary>
  private static async Task<Result<T>> ReadReviewResultAsync<T>(HttpResponseMessage response, CancellationToken cancellationToken)
  {
    var body = await response.Content.ReadAsStringAsync(cancellationToken);
    if (response.IsSuccessStatusCode)
    {
      var value = JsonConvert.DeserializeObject<T>(body);
      return value is null ? Result<T>.Error("Server nevrátil platnou odpověď.") : Result<T>.Success(value);
    }
    return response.StatusCode switch
    {
      HttpStatusCode.NotFound => Result<T>.NotFound(),
      HttpStatusCode.BadRequest => Result<T>.Invalid(new ValidationError("Review", body)),
      _ => Result<T>.Error($"{(int)response.StatusCode} {response.ReasonPhrase} — {body}")
    };
  }
  /// <inheritdoc/>
  public async Task<DataModelComparisonDTO?> GetDataModelChanges(Guid dataModelId, CancellationToken cancellationToken)
  {
    _logger.LogDebug($"{nameof(GetDataModelChanges)} starting. dataModelId={dataModelId}");
    var fluent = new FluentClient(_httpClient);
    try
    {
      var response = await fluent
        .GetAsync($"datamodels/{dataModelId}/changes")
        .WithCancellationToken(cancellationToken)
        .As<GetDataModelChangesResponse>();
      return response?.Comparison;
    }
    catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
    {
      _logger.LogInformation($"{nameof(GetDataModelChanges)}: model {dataModelId} nebyl nalezen.");
      return null;
    }
    catch (Exception ex) when (
      ex.GetType().Name == "ApiException" &&
      (ex.Message.Contains("404") || ex.Message.Contains("NotFound") || ex.Message.Contains("Not Found")))
    {
      _logger.LogInformation($"{nameof(GetDataModelChanges)}: model {dataModelId} nebyl nalezen.");
      return null;
    }
  }

  /// <inheritdoc/>
  public async Task<Contracts.DataModels.DeploymentChangesSummaryDTO?> GetDeploymentChangesSummary(
    string deploymentCode, string deploymentName, List<Guid> dataModelIds, CancellationToken cancellationToken)
  {
    _logger.LogDebug($"{nameof(GetDeploymentChangesSummary)} starting. deploymentCode={deploymentCode}, modelCount={dataModelIds?.Count}");
    var fluent = new FluentClient(_httpClient);
    var response = await fluent
      .PostAsync("datamodels/deployment/changes/summary")
      .WithBody(new
      {
        DeploymentCode = deploymentCode,
        DeploymentName = deploymentName,
        DataModelIds = dataModelIds ?? new List<Guid>()
      })
      .WithCancellationToken(cancellationToken)
      .As<Contracts.DataModels.GetDeploymentChangesSummaryResponse>();
    return response?.Summary;
  }

  /// <inheritdoc/>
  public async Task<GetDashboardSummaryResponse> GetDashboardSummary(CancellationToken cancellationToken = default)
  {
    _logger.LogDebug($"{nameof(GetDashboardSummary)} starting.");
    var fluent = new FluentClient(_httpClient);
    var response = await fluent
      .GetAsync("dashboard/summary")
      .WithCancellationToken(cancellationToken)
      .As<GetDashboardSummaryResponse>();
    return response ?? new GetDashboardSummaryResponse
    {
      Summary = new DashboardSummaryDTO(0, 0, 0)
    };
  }

  /// <inheritdoc/>
  public async Task<MapLayoutDTO?> GetMapLayout(string key, CancellationToken cancellationToken)
  {
    _logger.LogDebug($"{nameof(GetMapLayout)} starting. key={key}");
    try
    {
      var fluent = new FluentClient(_httpClient);
      return await fluent
        .GetAsync($"maplayouts/{Uri.EscapeDataString(key)}")
        .WithCancellationToken(cancellationToken)
        .As<MapLayoutDTO>();
    }
    catch (Exception)
    {
      return null;
    }
  }

  /// <inheritdoc/>
  public async Task<Result> SaveMapLayout(string key, string diagramJson, CancellationToken cancellationToken)
  {
    _logger.LogDebug($"{nameof(SaveMapLayout)} starting. key={key}");
    var fluent = new FluentClient(_httpClient);
    var result = await fluent
      .PutAsync($"maplayouts/{Uri.EscapeDataString(key)}")
      .WithBody(new { Key = key, DiagramJson = diagramJson })
      .WithCancellationToken(cancellationToken)
      .AsResult<object>();
    return result.IsSuccess ? Result.NoContent() : Result.Error(string.Join("; ", result.Errors));
  }

  /// <inheritdoc/>
  public async Task<Result> DeleteMapLayout(string key, CancellationToken cancellationToken)
  {
    _logger.LogDebug($"{nameof(DeleteMapLayout)} starting. key={key}");
    try
    {
      var fluent = new FluentClient(_httpClient);
      var response = await fluent
        .DeleteAsync($"maplayouts/{Uri.EscapeDataString(key)}")
        .WithCancellationToken(cancellationToken)
        .AsMessage();
      return response.IsSuccessStatusCode ? Result.Success() : Result.Error($"HTTP {(int)response.StatusCode}");
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, $"{nameof(DeleteMapLayout)} failed.");
      return Result.Error(ex.Message);
    }
  }
}

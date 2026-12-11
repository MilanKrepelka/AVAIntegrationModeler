namespace AVAIntegrationModeler.API.DeploymentReviews;

/// <summary>
/// Společné mapování <see cref="Result{T}"/> na HTTP odpověď pro endpointy zhodnocení nasazení.
/// </summary>
internal static class DeploymentReviewResponses
{
  /// <summary>
  /// Odešle odpověď podle stavu výsledku: NotFound → 404, Invalid → 400, Error → 500, jinak 200.
  /// </summary>
  public static async Task SendAsync<TRequest, TResponse>(
    Endpoint<TRequest, TResponse> endpoint, Result<TResponse> result, CancellationToken cancellationToken)
    where TRequest : notnull
  {
    switch (result.Status)
    {
      case ResultStatus.NotFound:
        await endpoint.HttpContext.Response.SendNotFoundAsync(cancellationToken);
        return;
      case ResultStatus.Invalid:
        foreach (var error in result.ValidationErrors)
          endpoint.ValidationFailures.Add(new(error.Identifier ?? "Review", error.ErrorMessage));
        await endpoint.HttpContext.Response.SendErrorsAsync(endpoint.ValidationFailures, 400, cancellation: cancellationToken);
        return;
      case ResultStatus.Ok:
        await endpoint.HttpContext.Response.SendOkAsync(result.Value, cancellation: cancellationToken);
        return;
      default:
        endpoint.ValidationFailures.Add(new("Review", string.Join("; ", result.Errors)));
        await endpoint.HttpContext.Response.SendErrorsAsync(endpoint.ValidationFailures, 500, cancellation: cancellationToken);
        return;
    }
  }
}

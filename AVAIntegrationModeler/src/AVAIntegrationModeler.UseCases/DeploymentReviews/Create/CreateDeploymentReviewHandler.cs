using AVAIntegrationModeler.Contracts;
using AVAIntegrationModeler.Contracts.DeploymentReviews;
using AVAIntegrationModeler.Domain.DeploymentAggregate.Specifications;
using AVAIntegrationModeler.Domain.DeploymentReviewAggregate;
using AVAIntegrationModeler.Domain.DeploymentReviewAggregate.Specifications;
using AVAIntegrationModeler.UseCases.DeploymentReviews.Mapping;
using AVAIntegrationModeler.UseCases.Deployments;
using AVAIntegrationModeler.UseCases.Deployments.Status;
using AVAIntegrationModeler.Contracts.Deployments;

namespace AVAIntegrationModeler.UseCases.DeploymentReviews.Create;

/// <summary>
/// Handler příkazu <see cref="CreateDeploymentReviewCommand"/>.
/// Založí nové kolo, převezme z předchozího kola zamítnuté nálezy a otevřené nálezy předchozího kola,
/// které se v novém kole už nevyskytují, automaticky označí jako vyřešené.
/// </summary>
public class CreateDeploymentReviewHandler(
  IDeploymentRepository deploymentRepository,
  IRepository<DeploymentReview> reviewRepository,
  IDeploymentsQueryService deploymentsQueryService,
  TimeProvider timeProvider
) : ICommandHandler<CreateDeploymentReviewCommand, Result<DeploymentReviewDTO>>
{
  /// <inheritdoc/>
  public async Task<Result<DeploymentReviewDTO>> Handle(CreateDeploymentReviewCommand request, CancellationToken cancellationToken)
  {
    if (string.IsNullOrWhiteSpace(request.DeploymentCode))
      return Invalid(nameof(request.DeploymentCode), "Kód nasazení je povinný.");
    if (request.Review is null)
      return Invalid(nameof(request.Review), "Zhodnocení je povinné.");
    if (!Enum.IsDefined(request.Review.Verdict))
      return Invalid(nameof(request.Review.Verdict), "Neplatný verdikt.");

    var deployment = await deploymentRepository.FirstOrDefaultAsync(
      new DeploymentByCodeSpec(request.DeploymentCode), cancellationToken);
    if (deployment is null)
      return Result<DeploymentReviewDTO>.NotFound();

    var previous = await reviewRepository.FirstOrDefaultAsync(
      new LatestDeploymentReviewSpec(deployment.Id), cancellationToken);

    var now = timeProvider.GetUtcNow().UtcDateTime;
    DeploymentReview review;
    try
    {
      review = new DeploymentReview(
        request.Review.Id,
        deployment.Id,
        (previous?.Round ?? 0) + 1,
        string.IsNullOrWhiteSpace(request.Review.Author) ? "Claude" : request.Review.Author,
        request.Review.Verdict,
        now);
      review.SetSummary(request.Review.Summary);

      foreach (var dto in request.Review.Findings ?? [])
      {
        if (!Enum.IsDefined(dto.Severity))
          throw new ArgumentException($"Neplatná závažnost nálezu {dto.RuleCode}.", nameof(dto.Severity));
        review.AddFinding(dto.Id, dto.RuleCode, dto.Severity, dto.Message)
          .SetModel(dto.ModelCode, dto.ModelId)
          .SetFieldName(dto.FieldName)
          .SetSuggestion(dto.Suggestion);
      }
    }
    catch (ArgumentException ex)
    {
      return Invalid(ex.ParamName ?? "Review", ex.Message);
    }

    if (previous is not null)
    {
      review.CarryOverDismissedFrom(previous, now);
      previous.ResolveFindingsAbsentIn(review, now);
      // Předchozí kolo je sledované stejným DbContextem – jeho změny se uloží spolu s novým kolem.
      await reviewRepository.UpdateAsync(previous, cancellationToken);
    }

    await reviewRepository.AddAsync(review, cancellationToken);

    // Verdikt K opravě vrací nasazení analytikovi.
    if (review.Verdict == ReviewVerdict.ChangesRequested)
      await DeploymentStatusWorkflow.ApplyAsync(
        deploymentRepository, deployment, DeploymentStatus.ChangesRequested, now, review.Author,
        $"Zhodnocení kolo {review.Round}: K opravě ({review.OpenFindingsCount} otevřených nálezů).",
        isAutomatic: true, DeploymentStatusWorkflow.ReviewChangesRequestedFrom, cancellationToken);

    deploymentsQueryService.InvalidateCache(Datasource.Database);

    return Result<DeploymentReviewDTO>.Success(DeploymentReviewMapper.MapToDTO(review)!);
  }

  private static Result<DeploymentReviewDTO> Invalid(string identifier, string message)
    => Result<DeploymentReviewDTO>.Invalid(new ValidationError { Identifier = identifier, ErrorMessage = message });
}

using AVAIntegrationModeler.Contracts.DeploymentReviews;
using AVAIntegrationModeler.Domain.DeploymentReviewAggregate;

namespace AVAIntegrationModeler.UseCases.DeploymentReviews.Mapping;

/// <summary>
/// Mapování agregátu <see cref="DeploymentReview"/> na DTO.
/// </summary>
public static class DeploymentReviewMapper
{
  /// <summary>
  /// Převede zhodnocení na DTO. Nálezy řadí podle závažnosti, modelu, pole a pravidla.
  /// </summary>
  public static DeploymentReviewDTO? MapToDTO(DeploymentReview? review)
  {
    if (review is null) return null;

    return new DeploymentReviewDTO
    {
      Id = review.Id,
      DeploymentId = review.DeploymentId,
      Round = review.Round,
      CreatedAtUtc = review.CreatedAtUtc,
      Author = review.Author,
      Verdict = review.Verdict,
      Summary = review.Summary,
      Findings = review.Findings
        .OrderBy(f => f.Severity)
        .ThenBy(f => f.ModelCode, StringComparer.OrdinalIgnoreCase)
        .ThenBy(f => f.FieldName, StringComparer.OrdinalIgnoreCase)
        .ThenBy(f => f.RuleCode, StringComparer.OrdinalIgnoreCase)
        .Select(MapToDTO)
        .ToList()
    };
  }

  /// <summary>
  /// Převede nález na DTO.
  /// </summary>
  public static DeploymentReviewFindingDTO MapToDTO(DeploymentReviewFinding finding)
  {
    Guard.Against.Null(finding, nameof(finding));
    return new DeploymentReviewFindingDTO
    {
      Id = finding.Id,
      RuleCode = finding.RuleCode,
      Severity = finding.Severity,
      ModelCode = finding.ModelCode,
      ModelId = finding.ModelId,
      FieldName = finding.FieldName,
      Message = finding.Message,
      Suggestion = finding.Suggestion,
      Status = finding.Status,
      ResolutionNote = finding.ResolutionNote,
      StatusChangedAtUtc = finding.StatusChangedAtUtc
    };
  }
}

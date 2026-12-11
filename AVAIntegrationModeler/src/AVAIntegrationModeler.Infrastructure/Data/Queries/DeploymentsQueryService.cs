using AVAIntegrationModeler.Contracts;
using AVAIntegrationModeler.Contracts.DTO;
using AVAIntegrationModeler.Contracts.DeploymentReviews;
using AVAIntegrationModeler.Domain.DeploymentAggregate;
using AVAIntegrationModeler.UseCases.Deployments;
using AVAIntegrationModeler.UseCases.Deployments.Mapping;
using Microsoft.Extensions.Caching.Memory;

namespace AVAIntegrationModeler.Infrastructure.Data.Queries;

/// <summary>
/// Implementace dotazovací služby pro nasazení.
/// </summary>
public class DeploymentsQueryService(
  AppDbContext databaseContext,
  IMemoryCache memoryCache) : IDeploymentsQueryService
{
  private const string CacheKey = "DeploymentListQuery";

  /// <inheritdoc />
  public async Task<IEnumerable<DeploymentDTO>> ListAsync()
  {
    var result = await memoryCache.GetOrCreateAsync(
      CacheKey,
      async entry =>
      {
        entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);
        entry.SlidingExpiration = TimeSpan.FromMinutes(2);
        entry.Priority = CacheItemPriority.Normal;

        var deployments = await databaseContext.Deployments
          .Include(d => d.DataModels)
          .ToListAsync();
        var latest = await LoadLatestReviewsAsync(null, CancellationToken.None);
        return deployments.Select(d => WithLatestReview(DeploymentMapper.MapToDTO(d)!, latest)).ToList();
      });

    return result!;
  }

  /// <inheritdoc />
  public async Task<DeploymentDTO> GetDeployment(Guid id, CancellationToken cancellationToken)
  {
    var deployment = await databaseContext.Deployments
      .Include(d => d.DataModels)
      .FirstOrDefaultAsync(d => d.Id == id, cancellationToken);
    if (deployment is null)
      throw new NotFoundException(id.ToString(), nameof(Deployment));
    var latest = await LoadLatestReviewsAsync(deployment.Id, cancellationToken);
    return WithLatestReview(DeploymentMapper.MapToDTO(deployment)!, latest);
  }

  /// <inheritdoc />
  public async Task<DeploymentDTO> GetDeployment(string code, CancellationToken cancellationToken)
  {
    var deployment = await databaseContext.Deployments
      .Include(d => d.DataModels)
      .FirstOrDefaultAsync(d => d.Code == code, cancellationToken);
    if (deployment is null)
      throw new NotFoundException(code, nameof(Deployment));
    var latest = await LoadLatestReviewsAsync(deployment.Id, cancellationToken);
    return WithLatestReview(DeploymentMapper.MapToDTO(deployment)!, latest);
  }

  /// <inheritdoc />
  public async Task<IEnumerable<DeploymentDTO>> ListRecentAsync(int count, CancellationToken cancellationToken = default)
  {
    var all = await ListAsync();
    return all.TakeLast(count);
  }

  /// <inheritdoc />
  public async Task<bool> ExistsByCodeAsync(string code, CancellationToken cancellationToken)
    => await databaseContext.Deployments.AnyAsync(d => d.Code == code, cancellationToken);

  /// <inheritdoc />
  public void InvalidateCache(Datasource datasource)
    => memoryCache.Remove(CacheKey);

  /// <summary>
  /// Souhrn posledního kola zhodnocení nasazení.
  /// </summary>
  private sealed record LatestReviewInfo(int Round, ReviewVerdict Verdict, DateTime CreatedAtUtc, int OpenFindings);

  /// <summary>
  /// Načte souhrn posledního kola zhodnocení pro všechna nasazení (nebo jen pro jedno).
  /// </summary>
  private async Task<Dictionary<Guid, LatestReviewInfo>> LoadLatestReviewsAsync(Guid? deploymentId, CancellationToken cancellationToken)
  {
    var query = databaseContext.DeploymentReviews.AsNoTracking();
    if (deploymentId.HasValue)
      query = query.Where(r => r.DeploymentId == deploymentId.Value);

    var rows = await query
      .Select(r => new
      {
        r.DeploymentId,
        r.Round,
        r.Verdict,
        r.CreatedAtUtc,
        OpenFindings = r.Findings.Count(f => f.Status == ReviewFindingStatus.Open)
      })
      .ToListAsync(cancellationToken);

    return rows
      .GroupBy(r => r.DeploymentId)
      .Select(g => g.OrderByDescending(r => r.Round).First())
      .ToDictionary(r => r.DeploymentId, r => new LatestReviewInfo(r.Round, r.Verdict, r.CreatedAtUtc, r.OpenFindings));
  }

  /// <summary>
  /// Doplní do DTO nasazení souhrn posledního zhodnocení.
  /// </summary>
  private static DeploymentDTO WithLatestReview(DeploymentDTO dto, Dictionary<Guid, LatestReviewInfo> latest)
    => latest.TryGetValue(dto.Id, out var info)
      ? dto with
      {
        LatestReviewRound = info.Round,
        LatestReviewVerdict = info.Verdict,
        LatestReviewAtUtc = info.CreatedAtUtc,
        LatestReviewOpenFindings = info.OpenFindings
      }
      : dto;
}
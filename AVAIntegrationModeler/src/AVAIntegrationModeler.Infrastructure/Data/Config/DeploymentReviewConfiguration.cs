using AVAIntegrationModeler.Domain.DeploymentAggregate;
using AVAIntegrationModeler.Domain.DeploymentReviewAggregate;

namespace AVAIntegrationModeler.Infrastructure.Data.Config;

/// <summary>
/// EF konfigurace agregátu <see cref="DeploymentReview"/>.
/// </summary>
public class DeploymentReviewConfiguration : IEntityTypeConfiguration<DeploymentReview>
{
  /// <inheritdoc/>
  public void Configure(EntityTypeBuilder<DeploymentReview> builder)
  {
    builder.ToTable("DeploymentReviews");
    builder.HasKey(e => e.Id);
    builder.Property(e => e.Id).ValueGeneratedNever();

    builder.Property(e => e.DeploymentId).IsRequired();
    builder.Property(e => e.Round).IsRequired();
    builder.Property(e => e.Author).IsRequired().HasMaxLength(100);
    builder.Property(e => e.Verdict).IsRequired().HasConversion<string>().HasMaxLength(50);
    builder.Property(e => e.Summary).IsRequired(false);
    builder.Property(e => e.CreatedAtUtc).IsRequired();

    builder.HasIndex(e => new { e.DeploymentId, e.Round }).IsUnique();

    // Smazání nasazení smaže i jeho zhodnocení.
    builder.HasOne<Deployment>()
      .WithMany()
      .HasForeignKey(e => e.DeploymentId)
      .OnDelete(DeleteBehavior.Cascade);

    builder.HasMany(e => e.Findings)
      .WithOne()
      .HasForeignKey(f => f.ReviewId)
      .OnDelete(DeleteBehavior.Cascade);
    builder.Navigation(e => e.Findings).UsePropertyAccessMode(PropertyAccessMode.Field);

    builder.Ignore(e => e.OpenFindingsCount);
  }
}

/// <summary>
/// EF konfigurace entity <see cref="DeploymentReviewFinding"/>.
/// </summary>
public class DeploymentReviewFindingConfiguration : IEntityTypeConfiguration<DeploymentReviewFinding>
{
  /// <inheritdoc/>
  public void Configure(EntityTypeBuilder<DeploymentReviewFinding> builder)
  {
    builder.ToTable("DeploymentReviewFindings");
    builder.HasKey(e => e.Id);
    builder.Property(e => e.Id).ValueGeneratedNever();

    builder.Property(e => e.ReviewId).IsRequired();
    builder.Property(e => e.RuleCode).IsRequired().HasMaxLength(50);
    builder.Property(e => e.Severity).IsRequired().HasConversion<string>().HasMaxLength(50);
    builder.Property(e => e.ModelCode).IsRequired(false).HasMaxLength(200);
    builder.Property(e => e.ModelId).IsRequired(false);
    builder.Property(e => e.FieldName).IsRequired(false).HasMaxLength(200);
    builder.Property(e => e.Message).IsRequired().HasMaxLength(4000);
    builder.Property(e => e.Suggestion).IsRequired(false).HasMaxLength(4000);
    builder.Property(e => e.Status).IsRequired().HasConversion<string>().HasMaxLength(50);
    builder.Property(e => e.ResolutionNote).IsRequired(false).HasMaxLength(2000);
    builder.Property(e => e.StatusChangedAtUtc).IsRequired(false);

    builder.Ignore(e => e.MatchKey);
  }
}

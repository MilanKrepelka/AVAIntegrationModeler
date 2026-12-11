using AVAIntegrationModeler.Domain.DeploymentAggregate;

namespace AVAIntegrationModeler.Infrastructure.Data.Config;

/// <summary>
/// EF konfigurace historie změn stavu nasazení.
/// </summary>
public class DeploymentStatusChangeConfiguration : IEntityTypeConfiguration<DeploymentStatusChange>
{
  /// <inheritdoc/>
  public void Configure(EntityTypeBuilder<DeploymentStatusChange> builder)
  {
    builder.ToTable("DeploymentStatusChanges");
    builder.HasKey(e => e.Id);
    builder.Property(e => e.Id).ValueGeneratedNever();

    builder.Property(e => e.DeploymentId).IsRequired();
    builder.Property(e => e.FromStatus).IsRequired().HasConversion<string>().HasMaxLength(50);
    builder.Property(e => e.ToStatus).IsRequired().HasConversion<string>().HasMaxLength(50);
    builder.Property(e => e.ChangedAtUtc).IsRequired();
    builder.Property(e => e.ChangedBy).IsRequired().HasMaxLength(100);
    builder.Property(e => e.Note).IsRequired(false).HasMaxLength(2000);
    builder.Property(e => e.IsAutomatic).IsRequired();

    builder.HasIndex(e => new { e.DeploymentId, e.ChangedAtUtc });

    // Smazání nasazení smaže i jeho historii stavů.
    builder.HasOne<Deployment>()
      .WithMany()
      .HasForeignKey(e => e.DeploymentId)
      .OnDelete(DeleteBehavior.Cascade);
  }
}

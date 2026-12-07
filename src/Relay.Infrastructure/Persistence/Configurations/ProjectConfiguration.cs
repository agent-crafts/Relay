using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Relay.Domain.Entities;

namespace Relay.Infrastructure.Persistence.Configurations;

internal sealed class ProjectConfiguration : IEntityTypeConfiguration<Project>
{
    public void Configure(EntityTypeBuilder<Project> builder)
    {
        builder.ToTable("projects");
        builder.HasKey(a => a.Id).HasName("pk_projects");
        builder.Property(a => a.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(a => a.CreatedAtUtc).HasColumnName("created_at_utc").HasColumnType("timestamp with time zone");
        builder.Property(a => a.UpdatedAtUtc).HasColumnName("updated_at_utc").HasColumnType("timestamp with time zone").IsConcurrencyToken();
        builder.Property(a => a.Name).HasColumnName("name").HasMaxLength(Project.NameLimit).IsRequired();
        builder.Property(a => a.Description).HasColumnName("description").HasMaxLength(Project.DescriptionLimit);
        builder.Property(a => a.LogoUrl).HasColumnName("logo_url").HasMaxLength(Project.LogoUrlLimit);
        builder.Property(a => a.IsActive).HasColumnName("is_active");
        builder.HasQueryFilter(a => a.IsActive);
    }
}

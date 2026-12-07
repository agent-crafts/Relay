using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Relay.Domain.Entities;

namespace Relay.Infrastructure.Persistence.Configurations;

internal sealed class ProjectConfiguration : BaseEntityConfiguration<Project>
{
    public override void Configure(EntityTypeBuilder<Project> builder)
    {
        base.Configure(builder);
        builder.ToTable("projects");
        builder.HasKey(a => a.Id).HasName("pk_projects");
        builder.Property(a => a.Name).HasColumnName("name").HasMaxLength(Project.NameLimit).IsRequired();
        builder.Property(a => a.Description).HasColumnName("description").HasMaxLength(Project.DescriptionLimit);
        builder.Property(a => a.LogoUrl).HasColumnName("logo_url").HasMaxLength(Project.LogoUrlLimit);
        builder.Property(a => a.IsActive).HasColumnName("is_active");
        builder.HasQueryFilter(a => a.IsActive);
    }
}

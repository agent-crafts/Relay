using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Relay.Domain.Entities;

namespace Relay.Infrastructure.Persistence.Configurations;

internal sealed class ProjectMemberConfiguration : BaseEntityConfiguration<ProjectMember>
{
    public override void Configure(EntityTypeBuilder<ProjectMember> builder)
    {
        base.Configure(builder);
        builder.Ignore(a => a.UpdatedAtUtc);
        builder.Ignore(a => a.UpdatedBy);
        builder.ToTable("project_members");
        builder.HasKey(a => a.Id).HasName("pk_project_members");
        builder.Property(a => a.ProjectId).HasColumnName("project_id");
        builder.Property(a => a.UserId).HasColumnName("user_id");
        builder.HasIndex(a => new { a.ProjectId, a.UserId }).IsUnique().HasDatabaseName("ux_project_members_project_user");
        builder.HasOne<Project>().WithMany().HasForeignKey(a => a.ProjectId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<User>().WithMany().HasForeignKey(a => a.UserId).OnDelete(DeleteBehavior.Restrict);
    }
}

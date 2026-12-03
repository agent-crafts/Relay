using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Relay.Domain.Entities;

namespace Relay.Infrastructure.Persistence.Configurations;

internal sealed class TeamMemberConfiguration : IEntityTypeConfiguration<TeamMember>
{
    public void Configure(EntityTypeBuilder<TeamMember> builder)
    {
        builder.ToTable("team_members", table =>
        {
            table.HasCheckConstraint("ck_team_members_status", "status IN (0,1,2,3,4,5)");
            table.HasCheckConstraint("ck_team_members_reporting", "reports_to_id <> id");
            table.HasCheckConstraint("ck_team_members_inactive", "is_active OR status = 0");
        });
        builder.HasKey(a => a.Id).HasName("pk_team_members");
        builder.Property(a => a.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(a => a.CreatedAtUtc).HasColumnName("created_at_utc").HasColumnType("timestamp with time zone");
        builder.Property(a => a.UpdatedAtUtc).HasColumnName("updated_at_utc").HasColumnType("timestamp with time zone").IsConcurrencyToken();
        builder.Property(a => a.Name).HasColumnName("name").HasMaxLength(TeamMember.NameLimit).IsRequired();
        builder.Property(a => a.Icon).HasColumnName("icon").HasMaxLength(TeamMember.IconLimit).IsRequired();
        builder.Property(a => a.JobTitle).HasColumnName("job_title").HasMaxLength(TeamMember.JobTitleLimit).IsRequired();
        builder.Property(a => a.Description).HasColumnName("description").HasMaxLength(TeamMember.DescriptionLimit);
        builder.Property(a => a.AdditionalInstructions).HasColumnName("additional_instructions").HasMaxLength(TeamMember.AdditionalInstructionsLimit);
        builder.Property(a => a.AgentId).HasColumnName("agent_id");
        builder.Property(a => a.DepartmentId).HasColumnName("department_id");
        builder.Property(a => a.ReportsToId).HasColumnName("reports_to_id");
        builder.Property(a => a.Status).HasColumnName("status").HasConversion<int>();
        builder.Property(a => a.IsActive).HasColumnName("is_active");
        builder.HasQueryFilter(a => a.IsActive);
        builder.HasOne<Agent>().WithMany().HasForeignKey(a => a.AgentId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Department>().WithMany().HasForeignKey(a => a.DepartmentId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<TeamMember>().WithMany().HasForeignKey(a => a.ReportsToId).OnDelete(DeleteBehavior.Restrict);
    }
}

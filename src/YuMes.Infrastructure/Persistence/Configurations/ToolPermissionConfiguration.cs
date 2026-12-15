using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Relay.Domain.Entities;
namespace Relay.Infrastructure.Persistence.Configurations;
internal sealed class ToolPermissionConfiguration : BaseEntityConfiguration<ToolPermission>
{
    public override void Configure(EntityTypeBuilder<ToolPermission> builder)
    {
        base.Configure(builder);
        builder.Ignore(p => p.UpdatedAtUtc);
        builder.Ignore(p => p.UpdatedBy);
        builder.ToTable("tool_permissions", t => t.HasCheckConstraint("ck_tool_permissions_user_role", "role IN (0,1,2)"));
        builder.HasKey(p => p.Id).HasName("pk_tool_permissions");
        builder.Property(p => p.ToolId).HasColumnName("tool_id");
        builder.Property(p => p.Role).HasColumnName("role").HasConversion<int>();
        builder.HasIndex(p => new { p.ToolId, p.Role }).IsUnique().HasDatabaseName("ux_tool_permissions_tool_role");
    }
}

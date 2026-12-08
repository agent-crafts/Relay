using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Relay.Domain.Entities;
namespace Relay.Infrastructure.Persistence.Configurations;

internal sealed class AgentToolConfiguration : BaseEntityConfiguration<AgentTool>
{
    public override void Configure(EntityTypeBuilder<AgentTool> builder)
    {
        base.Configure(builder);
        builder.Ignore(p => p.UpdatedAtUtc);
        builder.Ignore(p => p.UpdatedBy);
        builder.ToTable("agent_tools");
        builder.HasKey(p => p.Id).HasName("pk_agent_tools");
        builder.Property(p => p.ToolId).HasColumnName("tool_id");
        builder.Property(p => p.AgentId).HasColumnName("agent_id");
        builder.HasOne<Agent>().WithMany().HasForeignKey(p => p.AgentId).OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(p => new { p.AgentId, p.ToolId }).IsUnique().HasDatabaseName("ux_agent_tools_agent_tool");
    }
}

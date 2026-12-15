using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Relay.Domain.Entities;

namespace Relay.Infrastructure.Persistence.Configurations;

internal sealed class McpToolConfiguration : BaseEntityConfiguration<McpTool>
{
    public override void Configure(EntityTypeBuilder<McpTool> builder)
    {
        base.Configure(builder);
        builder.ToTable("mcp_tools");
        builder.HasKey(tool => tool.Id).HasName("pk_mcp_tools");
        builder.Property(tool => tool.ToolId).HasColumnName("tool_id").IsRequired();
        builder.Property(tool => tool.McpServerId).HasColumnName("mcp_server_id").IsRequired();
        builder.Property(tool => tool.RemoteName).HasColumnName("remote_name").HasMaxLength(McpTool.RemoteNameLimit).IsRequired();
        builder.HasIndex(tool => tool.ToolId).IsUnique().HasDatabaseName("ux_mcp_tools_tool_id");
        builder.HasIndex(tool => new { tool.McpServerId, tool.RemoteName }).IsUnique().HasDatabaseName("ux_mcp_tools_server_remote_name");
        builder.HasOne<Tool>().WithOne().HasForeignKey<McpTool>(tool => tool.ToolId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<McpServer>().WithMany().HasForeignKey(tool => tool.McpServerId).OnDelete(DeleteBehavior.Restrict);
    }
}

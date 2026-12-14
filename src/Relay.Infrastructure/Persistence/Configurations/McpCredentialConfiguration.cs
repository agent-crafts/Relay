using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Relay.Domain.Entities;

namespace Relay.Infrastructure.Persistence.Configurations;

internal sealed class McpCredentialConfiguration : BaseEntityConfiguration<McpCredential>
{
    public override void Configure(EntityTypeBuilder<McpCredential> builder)
    {
        base.Configure(builder);
        builder.ToTable("mcp_credentials");
        builder.HasKey(x => x.Id).HasName("pk_mcp_credentials");
        builder.HasIndex(x => x.McpServerId).IsUnique().HasDatabaseName("ux_mcp_credentials_server_id");
        builder.Property(x => x.McpServerId).HasColumnName("mcp_server_id");
        builder.Property(x => x.Endpoint).HasColumnName("endpoint").HasMaxLength(McpServer.EndpointLimit).IsRequired();
        builder.Property(x => x.ProtectedToken).HasColumnName("protected_token").IsRequired();
        builder.Property(x => x.ExpiresAtUtc).HasColumnName("expires_at_utc").IsRequired();
        builder.Property(x => x.Revoked).HasColumnName("revoked").IsRequired();
        builder.HasOne<McpServer>().WithOne().HasForeignKey<McpCredential>(x => x.McpServerId).OnDelete(DeleteBehavior.Cascade);
    }
}

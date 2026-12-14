using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Relay.Domain.Entities;

namespace Relay.Infrastructure.Persistence.Configurations;

internal sealed class McpCredentialConfiguration : IEntityTypeConfiguration<McpCredentialRecord>
{
    public void Configure(EntityTypeBuilder<McpCredentialRecord> builder)
    {
        builder.ToTable("mcp_credentials");
        builder.HasKey(x => x.ServerId).HasName("pk_mcp_credentials");
        builder.Property(x => x.ServerId).HasColumnName("mcp_server_id");
        builder.Property(x => x.Endpoint).HasColumnName("endpoint").HasMaxLength(McpServer.EndpointLimit).IsRequired();
        builder.Property(x => x.ProtectedToken).HasColumnName("protected_token").IsRequired();
        builder.Property(x => x.ExpiresAtUtc).HasColumnName("expires_at_utc").IsRequired();
        builder.Property(x => x.Revoked).HasColumnName("revoked").IsRequired();
        builder.HasOne<McpServer>().WithOne().HasForeignKey<McpCredentialRecord>(x => x.ServerId).OnDelete(DeleteBehavior.Cascade);
    }
}

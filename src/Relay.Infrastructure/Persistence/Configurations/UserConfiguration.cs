using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Relay.Domain.Entities;

namespace Relay.Infrastructure.Persistence.Configurations;

internal sealed class UserConfiguration : BaseEntityConfiguration<User>
{
    public override void Configure(EntityTypeBuilder<User> builder)
    {
        base.Configure(builder);
        builder.ToTable("users", table => table.HasCheckConstraint("ck_users_role", "role IN (0, 1, 2)"));
        builder.HasKey(u => u.Id).HasName("pk_users");
        builder.Property(u => u.GoogleSubject).HasColumnName("google_subject").UseCollation("C").IsRequired();
        builder.HasIndex(u => u.GoogleSubject).IsUnique().HasDatabaseName("ux_users_google_subject");
        builder.Property(u => u.Email).HasColumnName("email").IsRequired();
        builder.Property(u => u.DisplayName).HasColumnName("display_name").IsRequired();
        builder.Property(u => u.PictureUrl).HasColumnName("picture_url");
        builder.Property(u => u.Role).HasColumnName("role").HasConversion<int>().IsRequired();
        builder.Property(u => u.IsActive).HasColumnName("is_active").IsRequired();
    }
}
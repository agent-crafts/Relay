using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Relay.Domain.Entities;

namespace Relay.Infrastructure.Persistence.Configurations;

internal sealed class DepartmentConfiguration : IEntityTypeConfiguration<Department>
{
    public void Configure(EntityTypeBuilder<Department> builder)
    {
        builder.ToTable("departments");
        builder.HasKey(a => a.Id).HasName("pk_departments");
        builder.Property(a => a.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(a => a.CreatedAtUtc).HasColumnName("created_at_utc").HasColumnType("timestamp with time zone");
        builder.Property(a => a.UpdatedAtUtc).HasColumnName("updated_at_utc").HasColumnType("timestamp with time zone").IsConcurrencyToken();
        builder.Property(a => a.IsActive).HasColumnName("is_active").IsRequired();
        builder.HasQueryFilter(a => a.IsActive);
        builder.Property(a => a.Name).HasColumnName("name").HasMaxLength(Department.NameLimit).IsRequired();
    }
}

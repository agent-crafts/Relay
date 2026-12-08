using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Relay.Domain.Entities;

namespace Relay.Infrastructure.Persistence.Configurations;

internal sealed class DepartmentConfiguration : BaseEntityConfiguration<Department>
{
    public override void Configure(EntityTypeBuilder<Department> builder)
    {
        base.Configure(builder);
        builder.ToTable("departments");
        builder.HasKey(a => a.Id).HasName("pk_departments");
        builder.Property(a => a.IsActive).HasColumnName("is_active").IsRequired();
        builder.Property(a => a.Description).HasColumnName("description").HasMaxLength(Department.DescriptionLimit);
        builder.HasQueryFilter(a => a.IsActive);
        builder.Property(a => a.Name).HasColumnName("name").HasMaxLength(Department.NameLimit).IsRequired();
    }
}

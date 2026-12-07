using Microsoft.EntityFrameworkCore;
using Relay.Domain.Entities;
using Relay.Domain.Repositories;
using Relay.Infrastructure.Persistence.Configurations;

namespace Relay.Infrastructure.Persistence;

public sealed class RelayDbContext(DbContextOptions<RelayDbContext> options, IApplicationContext? applicationContext = null) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Agent> Agents => Set<Agent>();
    public DbSet<AgentVersion> AgentVersions => Set<AgentVersion>();

    public DbSet<Department> Departments => Set<Department>();
    public DbSet<TeamMember> TeamMembers => Set<TeamMember>();

    public DbSet<Project> Projects => Set<Project>();
    public DbSet<ProjectMember> ProjectMembers => Set<ProjectMember>();

    internal Guid? CurrentUserId => applicationContext?.UserId;

    private void ApplyAudit()
    {
        foreach (var entry in ChangeTracker.Entries<Base>())
        {
            var actor = CurrentUserId;
            if (entry.State == EntityState.Added)
                entry.Property(e => e.CreatedBy).CurrentValue = actor;
            else if (entry.State == EntityState.Modified)
            {
                entry.Property(e => e.CreatedBy).IsModified = false;
                entry.Property(e => e.UpdatedBy).CurrentValue = actor;
            }
        }
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        ApplyAudit();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        ApplyAudit();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new UserConfiguration());
        modelBuilder.ApplyConfiguration(new AgentConfiguration());
        modelBuilder.ApplyConfiguration(new AgentVersionConfiguration());
        modelBuilder.ApplyConfiguration(new DepartmentConfiguration());
        modelBuilder.ApplyConfiguration(new TeamMemberConfiguration());
        modelBuilder.ApplyConfiguration(new ProjectConfiguration());
        modelBuilder.ApplyConfiguration(new ProjectMemberConfiguration());
        foreach (var entity in modelBuilder.Model.GetEntityTypes().Where(e => typeof(Base).IsAssignableFrom(e.ClrType)))
        {
            modelBuilder.Entity(entity.ClrType).Property(nameof(Base.CreatedBy)).HasColumnName("created_by");
            modelBuilder.Entity(entity.ClrType).Property(nameof(Base.UpdatedBy)).HasColumnName("updated_by");
        }
    }
}
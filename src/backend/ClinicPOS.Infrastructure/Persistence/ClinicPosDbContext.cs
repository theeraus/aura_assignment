using Microsoft.EntityFrameworkCore;
using ClinicPOS.Domain.Entities;
using ClinicPOS.Application.Interfaces;

namespace ClinicPOS.Infrastructure.Persistence;

/// <summary>
/// EF Core DbContext with automatic tenant scoping via Global Query Filters.
/// All queries on tenant-scoped entities are automatically filtered by TenantId.
/// </summary>
public class ClinicPosDbContext : DbContext, IApplicationDbContext
{
    private readonly Guid _tenantId;

    public ClinicPosDbContext(DbContextOptions<ClinicPosDbContext> options, ITenantProvider tenantProvider)
        : base(options)
    {
        _tenantId = tenantProvider.TenantId;
    }

    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<Branch> Branches => Set<Branch>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<Appointment> Appointments => Set<Appointment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply all IEntityTypeConfiguration from this assembly
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ClinicPosDbContext).Assembly);

        // ── Global Query Filters (Tenant Isolation) ───────────────────────
        // These filters ensure that every query automatically scopes to the current tenant.
        // This prevents data leakage between tenants without any per-query boilerplate.
        modelBuilder.Entity<Branch>().HasQueryFilter(e => e.TenantId == _tenantId);
        modelBuilder.Entity<User>().HasQueryFilter(e => e.TenantId == _tenantId);
        modelBuilder.Entity<Patient>().HasQueryFilter(e => e.TenantId == _tenantId);
        modelBuilder.Entity<Appointment>().HasQueryFilter(e => e.TenantId == _tenantId);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedAt = DateTime.UtcNow;
                    entry.Entity.UpdatedAt = DateTime.UtcNow;
                    break;
                case EntityState.Modified:
                    entry.Entity.UpdatedAt = DateTime.UtcNow;
                    break;
            }
        }

        // Auto-set TenantId for new tenant-scoped entities (prevents client-side spoofing)
        // Only set when TenantId is empty — allows DataSeeder to explicitly set TenantId
        foreach (var entry in ChangeTracker.Entries<TenantEntity>())
        {
            if (entry.State == EntityState.Added && entry.Entity.TenantId == Guid.Empty)
            {
                entry.Entity.TenantId = _tenantId;
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}

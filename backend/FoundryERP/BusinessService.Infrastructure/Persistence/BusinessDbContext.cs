
using BusinessService.Application.Interfaces;
using BusinessService.Domain.Entities;
using BusinessService.Domain.Interfaces;
using BusinessService.Infrastructure.Persistence.Extensions;
using Microsoft.EntityFrameworkCore;

namespace BusinessService.Infrastructure.Persistence;

public class BusinessDbContext : DbContext
{
    private readonly ITenantContext _tenantContext;

    internal Guid CurrentTenantId => _tenantContext.TenantId;

    public BusinessDbContext(
        DbContextOptions<BusinessDbContext> options,
        ITenantContext tenantContext)
        : base(options)
    {
        _tenantContext = tenantContext;
    }

    // DbSets
    public DbSet<Product> Products { get; set; }

    public DbSet<ProductCategory> ProductCategories { get; set; }

    public DbSet<Supplier> Suppliers { get; set; }
    // Model configuration
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(BusinessDbContext).Assembly);

        modelBuilder.ApplyTenantQueryFilters(this);
    }

    // Save changes
    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        ValidateTenantOwnership();

        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override async Task<int> SaveChangesAsync(
        bool acceptAllChangesOnSuccess,
        CancellationToken cancellationToken = default)
    {
        ValidateTenantOwnership();

        return await base.SaveChangesAsync(
            acceptAllChangesOnSuccess,
            cancellationToken);
    }

    // Check tenant
    private void ValidateTenantOwnership()
    {
        var currentTenantId = _tenantContext.TenantId;

        foreach (var entry in ChangeTracker.Entries<ITenantEntity>())
        {
            // Set tenant ID
            if (entry.State == EntityState.Added)
            {
                entry.Entity.TenantId = currentTenantId;
            }

            // Check tenant ownership
            else if (entry.State == EntityState.Modified ||
                     entry.State == EntityState.Deleted)
            {
                var originalTenantId = entry.OriginalValues
                    .GetValue<Guid>(nameof(ITenantEntity.TenantId));

                if (originalTenantId != currentTenantId ||
                    entry.Entity.TenantId != currentTenantId)
                {
                    throw new UnauthorizedAccessException(
                        "You cannot modify or delete data belonging to another tenant.");
                }
            }
        }
    }
}

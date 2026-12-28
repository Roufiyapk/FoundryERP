
using BusinessService.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace BusinessService.Infrastructure.Persistence.Extensions;

public static class TenantModelBuilderExtensions
{
    // Apply tenant filters
    public static void ApplyTenantQueryFilters(
        this ModelBuilder modelBuilder,
        BusinessDbContext context)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (typeof(ITenantEntity).IsAssignableFrom(entityType.ClrType))
            {
                var method = typeof(TenantModelBuilderExtensions)
                    .GetMethod(
                        nameof(SetTenantFilter),
                        BindingFlags.NonPublic | BindingFlags.Static)!
                    .MakeGenericMethod(entityType.ClrType);

                method.Invoke(null, new object[]
                {
                    modelBuilder,
                    context
                });
            }
        }
    }

    // Set tenant filter
    private static void SetTenantFilter<TEntity>(
        ModelBuilder modelBuilder,
        BusinessDbContext context)
        where TEntity : class, ITenantEntity
    {
        modelBuilder.Entity<TEntity>()
            .HasQueryFilter(entity =>
                entity.TenantId == context.CurrentTenantId);
    }
}

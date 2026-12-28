
using BusinessService.Application.Interfaces;
using BusinessService.Application.Interfaces.Repositories;
using BusinessService.Infrastructure.Repositories;
using BusinessService.Infrastructure.Tenancy;
using Microsoft.Extensions.DependencyInjection;

namespace BusinessService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services)
    {
        // Tenant services
        services.AddHttpContextAccessor();
        services.AddScoped<ITenantContext, TenantContext>();

        // Repositories
        services.AddScoped<IProductRepository, ProductRepository>();

        return services;
    }
}


using BusinessService.Application.Interfaces;
using BusinessService.Application.Interfaces.Repositories;
using BusinessService.Infrastructure.Repositories;
using BusinessService.Infrastructure.Tenancy;
using BusinessService.Infrastructure.Messaging;

using Microsoft.Extensions.DependencyInjection;

namespace BusinessService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services)
    {
        services.AddHttpContextAccessor();

        services.AddScoped<ITenantContext, TenantContext>();

        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IProductCategoryRepository, ProductCategoryRepository>();
        services.AddScoped<ISupplierRepository, SupplierRepository>();

        services.AddSingleton<RabbitMqConnection>();

        services.AddSingleton<TenantRegisteredConsumer>();

        services.AddHostedService<TenantRegisteredWorker>();

        return services;
    }
}

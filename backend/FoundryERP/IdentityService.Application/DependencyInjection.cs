
using IdentityService.Application.Interfaces.Services;
using IdentityService.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace IdentityService.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        services.AddScoped<
            ITenantRegistrationService,
            TenantRegistrationService>();

        return services;
    }
}

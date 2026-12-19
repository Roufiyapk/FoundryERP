using IdentityService.Application.DTOs.Tenants;

namespace IdentityService.Application.Interfaces.Services;

public interface ITenantRegistrationService
{
    Task<Guid> RegisterTenantAsync(RegisterTenantRequest request);

    Task<bool> VerifyEmailOtpAsync(VerifyEmailOtpRequest request);
}
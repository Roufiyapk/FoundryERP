using IdentityService.Domain.Entities;

namespace IdentityService.Application.Interfaces.Repositories;

public interface ITenantRepository
{
    Task AddAsync(Tenant tenant);

    Task<bool> TenantCodeExistsAsync(string tenantCode);

    Task<Tenant?> GetByIdAsync(Guid id);
}
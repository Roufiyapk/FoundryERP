using IdentityService.Domain.Entities;

namespace IdentityService.Application.Interfaces.Repositories;

public interface IPendingTenantRegistrationRepository
{
    Task AddAsync(PendingTenantRegistration registration);

    Task<PendingTenantRegistration?> GetByIdAsync(Guid id);

    Task<PendingTenantRegistration?> GetByAdminEmailAsync(string email);

    Task UpdateAsync(PendingTenantRegistration registration);

    Task DeleteAsync(Guid id);
}
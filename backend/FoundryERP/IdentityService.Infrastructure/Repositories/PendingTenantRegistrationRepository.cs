using IdentityService.Application.Interfaces.Repositories;
using IdentityService.Domain.Entities;
using IdentityService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace IdentityService.Infrastructure.Repositories;

public class PendingTenantRegistrationRepository
    : IPendingTenantRegistrationRepository
{
    private readonly IdentityDbContext _context;

    public PendingTenantRegistrationRepository(
        IdentityDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(PendingTenantRegistration registration)
    {
        await _context.PendingTenantRegistrations.AddAsync(registration);
    }

    public async Task<PendingTenantRegistration?> GetByIdAsync(Guid id)
    {
        return await _context.PendingTenantRegistrations
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<PendingTenantRegistration?> GetByAdminEmailAsync(
        string email)
    {
        return await _context.PendingTenantRegistrations
            .FirstOrDefaultAsync(x => x.AdminEmail == email);
    }

    public async Task UpdateAsync(
        PendingTenantRegistration registration)
    {
        _context.PendingTenantRegistrations.Update(registration);
        await Task.CompletedTask;
    }

    public async Task DeleteAsync(Guid id)
    {
        var registration = await GetByIdAsync(id);

        if (registration is not null)
        {
            _context.PendingTenantRegistrations.Remove(registration);
        }
    }
}
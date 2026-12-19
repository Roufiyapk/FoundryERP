using IdentityService.Application.DTOs.Roles;
using IdentityService.Application.Interfaces.Services;
using Microsoft.AspNetCore.Identity;

namespace IdentityService.Infrastructure.Services;

public class RoleService : IRoleService
{
    private readonly RoleManager<IdentityRole<Guid>> _roleManager;

    public RoleService(
        RoleManager<IdentityRole<Guid>> roleManager)
    {
        _roleManager = roleManager;
    }

    public async Task<List<RoleResponse>> GetRolesAsync()
    {
        var roles = _roleManager.Roles
            .Select(role => new RoleResponse
            {
                Id = role.Id,
                Name = role.Name ?? string.Empty
            })
            .ToList();

        return await Task.FromResult(roles);
    }
}
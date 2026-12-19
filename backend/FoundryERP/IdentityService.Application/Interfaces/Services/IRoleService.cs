using IdentityService.Application.DTOs.Roles;

namespace IdentityService.Application.Interfaces.Services;

public interface IRoleService
{
    Task<List<RoleResponse>> GetRolesAsync();
}
using IdentityService.Application.DTOs.Tenants;
using IdentityService.Application.DTOs.Users;

namespace IdentityService.Application.Interfaces.Services;

public interface IIdentityUserService
{
    Task<bool> AdminEmailExistsAsync(string email);

    Task<Guid> CreateAdminUserAsync(
        CreateAdminUserRequest request);

    Task<List<UserResponse>> GetUsersAsync(Guid tenantId);

    Task<UserResponse?> GetUserByIdAsync(
        Guid userId,
        Guid tenantId);

    Task<Guid> CreateUserAsync(
        CreateUserRequest request,
        Guid tenantId);

    Task<bool> UpdateUserAsync(
        Guid userId,
        Guid tenantId,
        UpdateUserRequest request);

    Task<bool> DeactivateUserAsync(
        Guid userId,
        Guid tenantId);

    Task<bool> ActivateUserAsync(
        Guid userId,
        Guid tenantId);
}
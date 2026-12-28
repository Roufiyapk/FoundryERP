
using IdentityService.Application.DTOs.Tenants;
using IdentityService.Application.DTOs.Users;
using IdentityService.Application.Interfaces.Services;
using IdentityService.Infrastructure.Identity.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace IdentityService.Infrastructure.Services;

public class IdentityUserService : IIdentityUserService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole<Guid>> _roleManager;
    private readonly ILogger<IdentityUserService> _logger;

    public IdentityUserService(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole<Guid>> roleManager,
        ILogger<IdentityUserService> logger)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _logger = logger;
    }

    public async Task<bool> AdminEmailExistsAsync(string email)
    {
        var normalizedEmail = email.Trim();

        var user = await _userManager.FindByEmailAsync(normalizedEmail);

        return user != null;
    }

    public async Task<Guid> CreateAdminUserAsync(
        CreateAdminUserRequest request)
    {
        _logger.LogInformation(
            "Company admin creation started. TenantId: {TenantId}",
            request.TenantId);

        var email = request.Email.Trim();

        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            TenantId = request.TenantId,
            FirstName = request.FirstName,
            LastName = request.LastName,
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            PasswordHash = request.PasswordHash
        };

        user.NormalizedUserName =
            _userManager.NormalizeName(user.UserName);

        user.NormalizedEmail =
            _userManager.NormalizeEmail(user.Email);

        var result = await _userManager.CreateAsync(user);

        if (!result.Succeeded)
        {
            _logger.LogWarning(
                "Company admin creation failed. TenantId: {TenantId}",
                request.TenantId);

            var errors = string.Join(
                ", ",
                result.Errors.Select(x => x.Description));

            throw new InvalidOperationException(
                $"Admin account creation failed: {errors}");
        }

        const string roleName = "CompanyAdmin";

        if (!await _roleManager.RoleExistsAsync(roleName))
        {
            _logger.LogError(
                "CompanyAdmin role does not exist. TenantId: {TenantId}",
                request.TenantId);

            await _userManager.DeleteAsync(user);

            throw new InvalidOperationException(
                "CompanyAdmin role does not exist.");
        }

        var roleResult = await _userManager.AddToRoleAsync(
            user,
            roleName);

        if (!roleResult.Succeeded)
        {
            await _userManager.DeleteAsync(user);

            _logger.LogError(
                "Company admin role assignment failed. UserId: {UserId}, TenantId: {TenantId}",
                user.Id,
                request.TenantId);

            var errors = string.Join(
                ", ",
                roleResult.Errors.Select(x => x.Description));

            throw new InvalidOperationException(
                $"Admin role assignment failed: {errors}");
        }

        _logger.LogInformation(
            "Company admin created successfully. UserId: {UserId}, TenantId: {TenantId}",
            user.Id,
            request.TenantId);

        return user.Id;
    }

    public async Task<List<UserResponse>> GetUsersAsync(Guid tenantId)
    {
        var users = await _userManager.Users
            .Where(u => u.TenantId == tenantId)
            .ToListAsync();

        var response = new List<UserResponse>();

        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);

            response.Add(new UserResponse
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email ?? string.Empty,
                IsActive = user.IsActive,
                Roles = roles
            });
        }

        _logger.LogDebug(
            "Users retrieved successfully. TenantId: {TenantId}, UserCount: {UserCount}",
            tenantId,
            response.Count);

        return response;
    }

    public async Task<UserResponse?> GetUserByIdAsync(
        Guid userId,
        Guid tenantId)
    {
        var user = await _userManager.Users
            .FirstOrDefaultAsync(u =>
                u.Id == userId &&
                u.TenantId == tenantId);

        if (user == null)
        {
            _logger.LogWarning(
                "User not found within tenant. UserId: {UserId}, TenantId: {TenantId}",
                userId,
                tenantId);

            return null;
        }

        var roles = await _userManager.GetRolesAsync(user);

        return new UserResponse
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email ?? string.Empty,
            IsActive = user.IsActive,
            Roles = roles
        };
    }

    public async Task<Guid> CreateUserAsync(
        CreateUserRequest request,
        Guid tenantId)
    {
        _logger.LogInformation(
            "User creation started. TenantId: {TenantId}",
            tenantId);

        var email = request.Email.Trim();

        if (await _userManager.FindByEmailAsync(email) != null)
        {
            _logger.LogWarning(
                "User creation rejected because email already exists. TenantId: {TenantId}",
                tenantId);

            throw new InvalidOperationException(
                "Email already exists.");
        }

        if (!await _roleManager.RoleExistsAsync(request.Role))
        {
            _logger.LogWarning(
                "User creation rejected because requested role is invalid. TenantId: {TenantId}",
                tenantId);

            throw new InvalidOperationException(
                "Invalid role.");
        }

        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            UserName = email,
            Email = email,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var result = await _userManager.CreateAsync(
            user,
            request.Password);

        if (!result.Succeeded)
        {
            _logger.LogWarning(
                "User creation failed. TenantId: {TenantId}",
                tenantId);

            var errors = string.Join(
                ", ",
                result.Errors.Select(x => x.Description));

            throw new InvalidOperationException(
                $"User creation failed: {errors}");
        }

        var roleResult = await _userManager.AddToRoleAsync(
            user,
            request.Role);

        if (!roleResult.Succeeded)
        {
            await _userManager.DeleteAsync(user);

            _logger.LogError(
                "User role assignment failed. UserId: {UserId}, TenantId: {TenantId}",
                user.Id,
                tenantId);

            var errors = string.Join(
                ", ",
                roleResult.Errors.Select(x => x.Description));

            throw new InvalidOperationException(
                $"Role assignment failed: {errors}");
        }

        _logger.LogInformation(
            "User created successfully. UserId: {UserId}, TenantId: {TenantId}",
            user.Id,
            tenantId);

        return user.Id;
    }

    public async Task<bool> UpdateUserAsync(
        Guid userId,
        Guid tenantId,
        UpdateUserRequest request)
    {
        var user = await _userManager.Users
            .FirstOrDefaultAsync(u =>
                u.Id == userId &&
                u.TenantId == tenantId);

        if (user == null)
        {
            _logger.LogWarning(
                "User update failed because user was not found. UserId: {UserId}, TenantId: {TenantId}",
                userId,
                tenantId);

            return false;
        }

        var email = request.Email.Trim();

        var existingUser = await _userManager.FindByEmailAsync(email);

        if (existingUser != null && existingUser.Id != userId)
        {
            _logger.LogWarning(
                "User update rejected because email already exists. UserId: {UserId}",
                userId);

            throw new InvalidOperationException(
                "Email already exists.");
        }

        user.FirstName = request.FirstName.Trim();
        user.LastName = request.LastName.Trim();
        user.Email = email;
        user.UserName = email;
        user.NormalizedEmail = _userManager.NormalizeEmail(email);
        user.NormalizedUserName = _userManager.NormalizeName(email);

        var result = await _userManager.UpdateAsync(user);

        if (!result.Succeeded)
        {
            _logger.LogError(
                "User update failed. UserId: {UserId}, TenantId: {TenantId}",
                userId,
                tenantId);

            var errors = string.Join(
                ", ",
                result.Errors.Select(x => x.Description));

            throw new InvalidOperationException(
                $"User update failed: {errors}");
        }

        _logger.LogInformation(
            "User updated successfully. UserId: {UserId}, TenantId: {TenantId}",
            userId,
            tenantId);

        return true;
    }

    public async Task<bool> DeactivateUserAsync(
        Guid userId,
        Guid tenantId)
    {
        var user = await _userManager.Users
            .FirstOrDefaultAsync(u =>
                u.Id == userId &&
                u.TenantId == tenantId);

        if (user == null)
        {
            _logger.LogWarning(
                "User deactivation failed because user was not found. UserId: {UserId}, TenantId: {TenantId}",
                userId,
                tenantId);

            return false;
        }

        // Prevent CompanyAdmin deactivation
        var roles = await _userManager.GetRolesAsync(user);

        if (roles.Contains("CompanyAdmin"))
        {
            _logger.LogWarning(
                "CompanyAdmin deactivation rejected. UserId: {UserId}, TenantId: {TenantId}",
                userId,
                tenantId);

            throw new InvalidOperationException(
                "CompanyAdmin account cannot be deactivated.");
        }

        if (!user.IsActive)
            return true;

        user.IsActive = false;

        var result = await _userManager.UpdateAsync(user);

        if (!result.Succeeded)
        {
            _logger.LogError(
                "User deactivation failed. UserId: {UserId}, TenantId: {TenantId}",
                userId,
                tenantId);

            var errors = string.Join(
                ", ",
                result.Errors.Select(x => x.Description));

            throw new InvalidOperationException(
                $"User deactivation failed: {errors}");
        }

        _logger.LogInformation(
            "User deactivated successfully. UserId: {UserId}, TenantId: {TenantId}",
            userId,
            tenantId);

        return true;
    }

    public async Task<bool> ActivateUserAsync(
        Guid userId,
        Guid tenantId)
    {
        var user = await _userManager.Users
            .FirstOrDefaultAsync(u =>
                u.Id == userId &&
                u.TenantId == tenantId);

        if (user == null)
        {
            _logger.LogWarning(
                "User activation failed because user was not found. UserId: {UserId}, TenantId: {TenantId}",
                userId,
                tenantId);

            return false;
        }

        // Prevent CompanyAdmin activation through employee management
        var roles = await _userManager.GetRolesAsync(user);

        if (roles.Contains("CompanyAdmin"))
        {
            _logger.LogWarning(
                "CompanyAdmin activation rejected. UserId: {UserId}, TenantId: {TenantId}",
                userId,
                tenantId);

            throw new InvalidOperationException(
                "CompanyAdmin account cannot be activated through employee management.");
        }

        if (user.IsActive)
            return true;

        user.IsActive = true;

        var result = await _userManager.UpdateAsync(user);

        if (!result.Succeeded)
        {
            _logger.LogError(
                "User activation failed. UserId: {UserId}, TenantId: {TenantId}",
                userId,
                tenantId);

            var errors = string.Join(
                ", ",
                result.Errors.Select(x => x.Description));

            throw new InvalidOperationException(
                $"User activation failed: {errors}");
        }

        _logger.LogInformation(
            "User activated successfully. UserId: {UserId}, TenantId: {TenantId}",
            userId,
            tenantId);

        return true;
    }
}

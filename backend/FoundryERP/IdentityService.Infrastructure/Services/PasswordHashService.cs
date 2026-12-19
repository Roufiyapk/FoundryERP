using IdentityService.Application.Interfaces.Services;
using IdentityService.Infrastructure.Identity.Entities;
using Microsoft.AspNetCore.Identity;

namespace IdentityService.Infrastructure.Services;

public class PasswordHashService : IPasswordHashService
{
    private readonly UserManager<ApplicationUser> _userManager;

    public PasswordHashService(
        UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    // Hash Password
    public string HashPassword(string password)
    {
        var user = new ApplicationUser();

        return _userManager.PasswordHasher.HashPassword(
            user,
            password);
    }

    // Validate Password
    public async Task<bool> ValidatePasswordAsync(
        string password,
        string email)
    {
        var user = new ApplicationUser
        {
            UserName = email,
            Email = email
        };

        foreach (var validator in _userManager.PasswordValidators)
        {
            var result = await validator.ValidateAsync(
                _userManager,
                user,
                password);

            if (!result.Succeeded)
            {
                return false;
            }
        }

        return true;
    }
}
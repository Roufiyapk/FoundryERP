namespace IdentityService.Application.Interfaces.Services;

public interface IPasswordHashService
{
    string HashPassword(string password);

    Task<bool> ValidatePasswordAsync(
        string password,
        string email);
}
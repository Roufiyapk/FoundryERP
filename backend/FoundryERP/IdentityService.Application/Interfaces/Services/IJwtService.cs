namespace IdentityService.Application.Interfaces.Services;

public interface IJwtService
{
    string GenerateToken(
        Guid userId,
        Guid tenantId,
        string email,
        IList<string> roles);
}
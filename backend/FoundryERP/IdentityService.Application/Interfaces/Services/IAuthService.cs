using IdentityService.Application.DTOs.Auth;

namespace IdentityService.Application.Interfaces.Services;

public interface IAuthService
{
    Task<LoginResponse> LoginAsync(LoginRequest request);
}
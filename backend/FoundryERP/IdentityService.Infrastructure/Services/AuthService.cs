
using IdentityService.Application.DTOs.Auth;
using IdentityService.Application.Interfaces.Repositories;
using IdentityService.Application.Interfaces.Services;
using IdentityService.Infrastructure.Identity.Entities;
using IdentityService.Infrastructure.Identity.Jwt;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace IdentityService.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ITenantRepository _tenantRepository;
    private readonly IJwtService _jwtService;
    private readonly ILogger<AuthService> _logger;
    private readonly JwtSettings _jwtSettings;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        ITenantRepository tenantRepository,
        IJwtService jwtService,
        ILogger<AuthService> logger,
        IOptions<JwtSettings> jwtSettings)
    {
        _userManager = userManager;
        _tenantRepository = tenantRepository;
        _jwtService = jwtService;
        _logger = logger;
        _jwtSettings = jwtSettings.Value;
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        _logger.LogInformation("User login attempt started.");

        var user = await _userManager.FindByEmailAsync(request.Email);

        if (user == null)
        {
            _logger.LogWarning(
                "Login failed because user was not found.");

            throw new UnauthorizedAccessException(
                "Invalid email or password.");
        }

        if (!user.IsActive)
        {
            _logger.LogWarning(
                "Login rejected because user account is inactive. UserId: {UserId}",
                user.Id);

            throw new UnauthorizedAccessException(
                "Your account is inactive.");
        }

        var isPasswordValid = await _userManager.CheckPasswordAsync(
            user,
            request.Password);

        if (!isPasswordValid)
        {
            _logger.LogWarning(
                "Login failed due to invalid credentials. UserId: {UserId}",
                user.Id);

            throw new UnauthorizedAccessException(
                "Invalid email or password.");
        }

        var tenant = await _tenantRepository.GetByIdAsync(user.TenantId);

        if (tenant == null || !tenant.IsActive)
        {
            _logger.LogWarning(
                "Login rejected because tenant is missing or inactive. TenantId: {TenantId}",
                user.TenantId);

            throw new UnauthorizedAccessException(
                "Company account is inactive.");
        }

        var roles = await _userManager.GetRolesAsync(user);

        var token = _jwtService.GenerateToken(
            user.Id,
            user.TenantId,
            user.Email!,
            roles);

        _logger.LogInformation(
            "User login successful. UserId: {UserId}, TenantId: {TenantId}",
            user.Id,
            user.TenantId);

        return new LoginResponse
        {
            AccessToken = token,
            ExpiresAt = DateTime.UtcNow.AddMinutes(
                _jwtSettings.ExpiryMinutes),
            UserId = user.Id,
            TenantId = user.TenantId,
            Email = user.Email!,
            Roles = roles
        };
    }
}

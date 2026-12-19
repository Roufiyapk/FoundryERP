namespace IdentityService.Application.DTOs.Tenants;

public class VerifyEmailOtpRequest
{
    public string AdminEmail { get; set; } = string.Empty;

    public string Otp { get; set; } = string.Empty;
}
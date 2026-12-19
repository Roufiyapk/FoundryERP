namespace IdentityService.Application.Interfaces.Services;

public interface IOtpService
{
    string GenerateOtp();

    string HashOtp(string otp);

    bool VerifyOtp(string otp, string hashedOtp);
}
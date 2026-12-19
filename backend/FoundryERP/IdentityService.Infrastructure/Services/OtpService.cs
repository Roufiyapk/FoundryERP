using System.Security.Cryptography;
using System.Text;
using IdentityService.Application.Interfaces.Services;
using Microsoft.Extensions.Configuration;

namespace IdentityService.Infrastructure.Services;

public class OtpService : IOtpService
{
    private readonly string _secretKey;

    public OtpService(IConfiguration configuration)
    {
        _secretKey = configuration["OtpSettings:SecretKey"]
            ?? throw new InvalidOperationException(
                "OTP secret key is missing.");
    }

    public string GenerateOtp()
    {
        var otp = RandomNumberGenerator.GetInt32(0, 1_000_000);

        return otp.ToString("D6");
    }

    public string HashOtp(string otp)
    {
        using var hmac = new HMACSHA256(
            Encoding.UTF8.GetBytes(_secretKey));

        var hash = hmac.ComputeHash(
            Encoding.UTF8.GetBytes(otp));

        return Convert.ToBase64String(hash);
    }

    public bool VerifyOtp(string otp, string hashedOtp)
    {
        var generatedHash = HashOtp(otp);

        var actualBytes = Convert.FromBase64String(hashedOtp);
        var generatedBytes = Convert.FromBase64String(generatedHash);

        return CryptographicOperations.FixedTimeEquals(
            actualBytes,
            generatedBytes);
    }
}
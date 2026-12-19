using IdentityService.Application.DTOs.Tenants;
using IdentityService.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace IdentityService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmailVerificationController : ControllerBase
{
    private readonly ITenantRegistrationService _tenantRegistrationService;

    public EmailVerificationController(
        ITenantRegistrationService tenantRegistrationService)
    {
        _tenantRegistrationService = tenantRegistrationService;
    }

    // POST: api/EmailVerification/verify-otp
    [HttpPost("verify-otp")]
    public async Task<IActionResult> VerifyEmailOtp(
        [FromBody] VerifyEmailOtpRequest request)
    {
        try
        {
            var result = await _tenantRegistrationService
                .VerifyEmailOtpAsync(request);

            if (!result)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Invalid or expired OTP."
                });
            }

            return Ok(new
            {
                success = true,
                message = "Email verified and company registration completed."
            });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new
            {
                success = false,
                message = ex.Message
            });
        }
    }
}
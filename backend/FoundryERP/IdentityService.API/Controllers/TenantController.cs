using IdentityService.Application.DTOs.Tenants;
using IdentityService.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace IdentityService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TenantController : ControllerBase
{
    private readonly ITenantRegistrationService _tenantRegistrationService;

    public TenantController(
        ITenantRegistrationService tenantRegistrationService)
    {
        _tenantRegistrationService = tenantRegistrationService;
    }

    // POST: api/Tenant/register
    [HttpPost("register")]
    public async Task<IActionResult> RegisterTenant(
        [FromBody] RegisterTenantRequest request)
    {
        try
        {
            await _tenantRegistrationService.RegisterTenantAsync(request);

            return Ok(new
            {
                success = true,
                message = "Registration successful. OTP has been sent to your email."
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
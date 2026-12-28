
using IdentityService.Application.DTOs.Users;
using IdentityService.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace IdentityService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UserController : ControllerBase
{
    private readonly IIdentityUserService _userService;

    public UserController(IIdentityUserService userService)
    {
        _userService = userService;
    }

    private Guid GetTenantId()
    {
        var tenantId = User.FindFirstValue("TenantId");

        if (!Guid.TryParse(tenantId, out var id))
        {
            throw new UnauthorizedAccessException(
                "Invalid tenant information.");
        }

        return id;
    }

    // GET: api/User
    [HttpGet]
    [Authorize(Roles = "CompanyAdmin")]
    public async Task<IActionResult> GetUsers()
    {
        var users = await _userService.GetUsersAsync(GetTenantId());

        return Ok(users);
    }

    // GET: api/User/{id}
    [HttpGet("{id:guid}")]
    [Authorize(Roles = "CompanyAdmin")]
    public async Task<IActionResult> GetUserById(Guid id)
    {
        var user = await _userService.GetUserByIdAsync(
            id,
            GetTenantId());

        if (user == null)
            return NotFound(new { message = "User not found." });

        return Ok(user);
    }

    // POST: api/User
    [HttpPost]
    [Authorize(Roles = "CompanyAdmin")]
    public async Task<IActionResult> CreateUser(
        [FromBody] CreateUserRequest request)
    {
        var userId = await _userService.CreateUserAsync(
            request,
            GetTenantId());

        return Ok(new
        {
            message = "User created successfully.",
            userId
        });
    }

    // PUT: api/User/{id}
    [HttpPut("{id:guid}")]
    [Authorize(Roles = "CompanyAdmin")]
    public async Task<IActionResult> UpdateUser(
        Guid id,
        [FromBody] UpdateUserRequest request)
    {
        var result = await _userService.UpdateUserAsync(
            id,
            GetTenantId(),
            request);

        if (!result)
            return NotFound(new { message = "User not found." });

        return Ok(new { message = "User updated successfully." });
    }

    // PATCH: api/User/{id}/deactivate
    [HttpPatch("{id:guid}/deactivate")]
    [Authorize(Roles = "CompanyAdmin")]
    public async Task<IActionResult> DeactivateUser(Guid id)
    {
        try
        {
            var result = await _userService.DeactivateUserAsync(
                id,
                GetTenantId());

            if (!result)
                return NotFound(new { message = "User not found." });

            return Ok(new
            {
                message = "User deactivated successfully."
            });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
    }

    // PATCH: api/User/{id}/activate
    [HttpPatch("{id:guid}/activate")]
    [Authorize(Roles = "CompanyAdmin")]
    public async Task<IActionResult> ActivateUser(Guid id)
    {
        try
        {
            var result = await _userService.ActivateUserAsync(
                id,
                GetTenantId());

            if (!result)
                return NotFound(new { message = "User not found." });

            return Ok(new
            {
                message = "User activated successfully."
            });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
    }
}

namespace IdentityService.Application.DTOs.Tenants;

public class RegisterTenantRequest
{
    // Company Details
    public string CompanyName { get; set; } = string.Empty;
    public string IndustryType { get; set; } = string.Empty;
    public string CompanyEmail { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;

    // Primary Admin Details
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string AdminEmail { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
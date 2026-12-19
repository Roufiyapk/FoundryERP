namespace IdentityService.Domain.Entities;

public class Tenant
{
    public Guid Id { get; set; }

    public string CompanyName { get; set; } = string.Empty;
    public string TenantCode { get; set; } = string.Empty;

    // Company Contact Details




    public string CompanyEmail { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string? Website { get; set; }

    // Company Information




    public string IndustryType { get; set; } = string.Empty;
    public string? LogoUrl { get; set; }
    public string? TaxRegistrationNumber { get; set; }

    // Address








    public string AddressLine1 { get; set; } = string.Empty;
    public string? AddressLine2 { get; set; }
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
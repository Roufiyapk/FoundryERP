namespace IdentityService.Domain.Entities;

public class PendingTenantRegistration
{
    public Guid Id { get; set; }

    public string CompanyName { get; set; } = string.Empty;
    public string IndustryType { get; set; } = string.Empty;
    public string CompanyEmail { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;



    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string AdminEmail { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;


    public string OtpHash { get; set; } = string.Empty;
    public DateTime OtpExpiresAt { get; set; }
    public int FailedAttempts { get; set; } = 0;

    public DateTime? LastOtpSentAt { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime ExpiresAt { get; set; }
}

using BusinessService.Domain.Interfaces;

namespace BusinessService.Domain.Entities;

public class Product : ITenantEntity
{
    public Guid Id { get; set; }

    public Guid TenantId { get; set; }

    public string SKU { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }
}

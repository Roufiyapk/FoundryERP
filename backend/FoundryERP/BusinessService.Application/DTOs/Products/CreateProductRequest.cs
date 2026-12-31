
namespace BusinessService.Application.DTOs.Products;

public class CreateProductRequest
{
    public string SKU { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }
    public Guid? CategoryId { get; set; }
}

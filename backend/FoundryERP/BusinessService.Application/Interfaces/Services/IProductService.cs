
using BusinessService.Application.DTOs.Products;

namespace BusinessService.Application.Interfaces.Services;

public interface IProductService
{
    Task<List<ProductResponse>> GetAllAsync();

    Task<ProductResponse?> GetByIdAsync(Guid id);

    Task<ProductResponse> CreateAsync(CreateProductRequest request);

    Task<bool> UpdateAsync(Guid id, UpdateProductRequest request);

    Task<bool> ActivateAsync(Guid id);

    Task<bool> DeactivateAsync(Guid id);

    Task<bool> DeleteAsync(Guid id);

    Task<bool> RestoreAsync(Guid id);
}

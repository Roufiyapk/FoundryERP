using BusinessService.Application.DTOs.Categories;

namespace BusinessService.Application.Interfaces.Services;

public interface IProductCategoryService
{
    Task<List<CategoryResponse>> GetAllAsync();

    Task<CategoryResponse?> GetByIdAsync(Guid id);

    Task<CategoryResponse> CreateAsync(CreateCategoryRequest request);

    Task<bool> UpdateAsync(Guid id, UpdateCategoryRequest request);

    Task<bool> ActivateAsync(Guid id);

    Task<bool> DeactivateAsync(Guid id);

    Task<bool> DeleteAsync(Guid id);

    Task<bool> RestoreAsync(Guid id);
}
using BusinessService.Application.DTOs.Categories;
using BusinessService.Application.Interfaces;
using BusinessService.Application.Interfaces.Repositories;
using BusinessService.Application.Interfaces.Services;
using BusinessService.Domain.Entities;

namespace BusinessService.Application.Services.Products;

public class ProductCategoryService : IProductCategoryService
{
    private readonly IProductCategoryRepository _repository;
    private readonly ITenantContext _tenantContext;

    public ProductCategoryService(
        IProductCategoryRepository repository,
        ITenantContext tenantContext)
    {
        _repository = repository;
        _tenantContext = tenantContext;
    }

    // Get all non-deleted categories
    public async Task<List<CategoryResponse>> GetAllAsync()
    {
        var categories = await _repository.GetAllAsync();

        return categories
            .Where(c => !c.IsDeleted)
            .Select(MapToResponse)
            .ToList();
    }

    // Get category by ID
    public async Task<CategoryResponse?> GetByIdAsync(Guid id)
    {
        var category = await _repository.GetByIdAsync(id);

        if (category is null)
            return null;

        return MapToResponse(category);
    }

    // Create category
    public async Task<CategoryResponse> CreateAsync(
        CreateCategoryRequest request)
    {
        var name = request.Name?.Trim();

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Category name is required.");

        var existing = await _repository.GetByNameAsync(name);

        if (existing is not null)
            throw new InvalidOperationException(
                "Category name already exists.");

        var category = new ProductCategory
        {
            Id = Guid.NewGuid(),
            TenantId = _tenantContext.TenantId,
            Name = name,
            Description = request.Description?.Trim(),
            IsActive = true,
            IsDeleted = false,
            CreatedAt = DateTime.UtcNow
        };

        await _repository.AddAsync(category);
        await _repository.SaveChangesAsync();

        return MapToResponse(category);
    }

    // Update category details
    public async Task<bool> UpdateAsync(
        Guid id,
        UpdateCategoryRequest request)
    {
        var category = await _repository.GetByIdAsync(id);

        if (category is null || category.IsDeleted)
            return false;

        var name = request.Name?.Trim();

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Category name is required.");

        var existing = await _repository.GetByNameAsync(name);

        if (existing is not null && existing.Id != id)
            throw new InvalidOperationException(
                "Category name already exists.");

        category.Name = name;
        category.Description = request.Description?.Trim();
        category.UpdatedAt = DateTime.UtcNow;

        await _repository.SaveChangesAsync();

        return true;
    }

    // Activate category
    public async Task<bool> ActivateAsync(Guid id)
    {
        var category = await _repository.GetByIdAsync(id);

        if (category is null || category.IsDeleted)
            return false;

        if (category.IsActive)
            return false;

        category.IsActive = true;
        category.UpdatedAt = DateTime.UtcNow;

        await _repository.SaveChangesAsync();

        return true;
    }

    // Deactivate category
    public async Task<bool> DeactivateAsync(Guid id)
    {
        var category = await _repository.GetByIdAsync(id);

        if (category is null || category.IsDeleted)
            return false;

        if (!category.IsActive)
            return false;

        category.IsActive = false;
        category.UpdatedAt = DateTime.UtcNow;

        await _repository.SaveChangesAsync();

        return true;
    }

    // Soft delete category
    public async Task<bool> DeleteAsync(Guid id)
    {
        var category = await _repository.GetByIdAsync(id);

        if (category is null || category.IsDeleted)
            return false;

        category.IsActive = false;
        category.IsDeleted = true;
        category.DeletedAt = DateTime.UtcNow;
        category.UpdatedAt = DateTime.UtcNow;

        await _repository.SaveChangesAsync();

        return true;
    }

    // Restore category
    public async Task<bool> RestoreAsync(Guid id)
    {
        var category = await _repository.GetByIdAsync(id);

        if (category is null || !category.IsDeleted)
            return false;

        category.IsDeleted = false;
        category.IsActive = false;
        category.DeletedAt = null;
        category.UpdatedAt = DateTime.UtcNow;

        await _repository.SaveChangesAsync();

        return true;
    }

    // Map response
    private static CategoryResponse MapToResponse(
        ProductCategory category)
    {
        return new CategoryResponse
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description,
            IsActive = category.IsActive,
            IsDeleted = category.IsDeleted,
            DeletedAt = category.DeletedAt,
            CreatedAt = category.CreatedAt,
            UpdatedAt = category.UpdatedAt
        };
    }
}
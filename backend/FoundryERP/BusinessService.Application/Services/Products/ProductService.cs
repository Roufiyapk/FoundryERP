using BusinessService.Application.DTOs.Products;
using BusinessService.Application.Interfaces;
using BusinessService.Application.Interfaces.Repositories;
using BusinessService.Application.Interfaces.Services;
using BusinessService.Domain.Entities;

namespace BusinessService.Application.Services.Products;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly IProductCategoryRepository _categoryRepository;

    public ProductService(
        IProductRepository productRepository,
        IProductCategoryRepository categoryRepository)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
    }

    // Get all 
    public async Task<List<ProductResponse>> GetAllAsync()
    {
        var products = await _productRepository.GetAllAsync();

        return products.Select(MapToResponse).ToList();
    }

    // Get product by ID
    public async Task<ProductResponse?> GetByIdAsync(Guid id)
    {
        var product = await _productRepository.GetByIdAsync(id);

        return product == null
            ? null
            : MapToResponse(product);
    }

    // Create product
    public async Task<ProductResponse> CreateAsync(
        CreateProductRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.SKU))
            throw new ArgumentException("SKU is required.");

        if (string.IsNullOrWhiteSpace(request.Name))
            throw new ArgumentException("Product name is required.");

        var sku = request.SKU.Trim();

        var existingProduct =
            await _productRepository.GetBySkuAsync(sku);

        if (existingProduct != null)
            throw new InvalidOperationException("SKU already exists.");

        await ValidateCategoryAsync(request.CategoryId);

        var product = new Product
        {
            Id = Guid.NewGuid(),
            SKU = sku,
            Name = request.Name.Trim(),
            Description = request.Description,
            CategoryId = request.CategoryId,
            IsActive = true,
            IsDeleted = false,
            CreatedAt = DateTime.UtcNow
        };

        await _productRepository.AddAsync(product);
        await _productRepository.SaveChangesAsync();

        var createdProduct =
            await _productRepository.GetByIdAsync(product.Id);

        return MapToResponse(createdProduct ?? product);
    }

    // Update product
    public async Task<bool> UpdateAsync(
        Guid id,
        UpdateProductRequest request)
    {
        var product = await _productRepository.GetByIdAsync(id);

        if (product == null || product.IsDeleted)
            return false;

        if (string.IsNullOrWhiteSpace(request.Name))
            throw new ArgumentException("Product name is required.");

        await ValidateCategoryAsync(request.CategoryId);

        product.Name = request.Name.Trim();
        product.Description = request.Description;
        product.CategoryId = request.CategoryId;
        product.UpdatedAt = DateTime.UtcNow;

        await _productRepository.UpdateAsync(product);
        await _productRepository.SaveChangesAsync();

        return true;
    }

    // Activate product
    public async Task<bool> ActivateAsync(Guid id)
    {
        var product = await _productRepository.GetByIdAsync(id);

        if (product == null || product.IsDeleted)
            return false;

        if (product.IsActive)
            return false;

        if (product.CategoryId.HasValue)
            await ValidateCategoryAsync(product.CategoryId);

        product.IsActive = true;
        product.UpdatedAt = DateTime.UtcNow;

        await _productRepository.UpdateAsync(product);
        await _productRepository.SaveChangesAsync();

        return true;
    }

    // Deactivate product
    public async Task<bool> DeactivateAsync(Guid id)
    {
        var product = await _productRepository.GetByIdAsync(id);

        if (product == null || product.IsDeleted)
            return false;

        if (!product.IsActive)
            return false;

        product.IsActive = false;
        product.UpdatedAt = DateTime.UtcNow;

        await _productRepository.UpdateAsync(product);
        await _productRepository.SaveChangesAsync();

        return true;
    }

    // Soft delete product
    public async Task<bool> DeleteAsync(Guid id)
    {
        var product = await _productRepository.GetByIdAsync(id);

        if (product == null || product.IsDeleted)
            return false;

        product.IsActive = false;
        product.IsDeleted = true;
        product.DeletedAt = DateTime.UtcNow;
        product.UpdatedAt = DateTime.UtcNow;

        await _productRepository.UpdateAsync(product);
        await _productRepository.SaveChangesAsync();

        return true;
    }

    // Restore archived product
    public async Task<bool> RestoreAsync(Guid id)
    {
        var product = await _productRepository.GetByIdAsync(id);

        if (product == null || !product.IsDeleted)
            return false;

        product.IsDeleted = false;
        product.IsActive = false;
        product.DeletedAt = null;
        product.UpdatedAt = DateTime.UtcNow;

        await _productRepository.UpdateAsync(product);
        await _productRepository.SaveChangesAsync();

        return true;
    }

    // Validate category
    private async Task ValidateCategoryAsync(Guid? categoryId)
    {
        if (!categoryId.HasValue)
            return;

        var category = await _categoryRepository
            .GetByIdAsync(categoryId.Value);

        if (category == null || category.IsDeleted)
            throw new InvalidOperationException(
                "Category not found.");

        if (!category.IsActive)
            throw new InvalidOperationException(
                "Selected category is inactive.");
    }

    // Map response
    private static ProductResponse MapToResponse(Product product)
    {
        return new ProductResponse
        {
            Id = product.Id,
            SKU = product.SKU,
            Name = product.Name,
            Description = product.Description,
            CategoryId = product.CategoryId,
            CategoryName = product.Category?.Name,
            IsActive = product.IsActive,
            IsDeleted = product.IsDeleted,
            DeletedAt = product.DeletedAt,
            CreatedAt = product.CreatedAt,
            UpdatedAt = product.UpdatedAt
        };
    }
}
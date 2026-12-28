
using BusinessService.Application.DTOs.Products;
using BusinessService.Application.Interfaces.Repositories;
using BusinessService.Application.Interfaces.Services;
using BusinessService.Domain.Entities;

namespace BusinessService.Application.Services.Products;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;

    public ProductService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    // Get all products
    public async Task<List<ProductResponse>> GetAllAsync()
    {
        var products = await _productRepository.GetAllAsync();

        return products.Select(MapToResponse).ToList();
    }

    // Get product by ID
    public async Task<ProductResponse?> GetByIdAsync(Guid id)
    {
        var product = await _productRepository.GetByIdAsync(id);

        return product == null ? null : MapToResponse(product);
    }

    // Create product
    public async Task<ProductResponse> CreateAsync(CreateProductRequest request)
    {
        var existingProduct = await _productRepository.GetBySkuAsync(request.SKU);

        if (existingProduct != null)
            throw new InvalidOperationException("SKU already exists.");

        var product = new Product
        {
            Id = Guid.NewGuid(),
            SKU = request.SKU,
            Name = request.Name,
            Description = request.Description,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await _productRepository.AddAsync(product);
        await _productRepository.SaveChangesAsync();

        return MapToResponse(product);
    }

    // Update product
    public async Task<bool> UpdateAsync(Guid id, UpdateProductRequest request)
    {
        var product = await _productRepository.GetByIdAsync(id);

        if (product == null)
            return false;

        product.Name = request.Name;
        product.Description = request.Description;
        product.IsActive = request.IsActive;
        product.UpdatedAt = DateTime.UtcNow;

        await _productRepository.SaveChangesAsync();

        return true;
    }

    // Delete product
    public async Task<bool> DeleteAsync(Guid id)
    {
        var product = await _productRepository.GetByIdAsync(id);

        if (product == null)
            return false;

        await _productRepository.DeleteAsync(product);
        await _productRepository.SaveChangesAsync();

        return true;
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
            IsActive = product.IsActive,
            CreatedAt = product.CreatedAt,
            UpdatedAt = product.UpdatedAt
        };
    }
}

using BusinessService.Domain.Entities;

namespace BusinessService.Application.Interfaces;

public interface IProductCategoryRepository
{
    Task<List<ProductCategory>> GetAllAsync();

    Task<ProductCategory?> GetByIdAsync(Guid id);

    Task<ProductCategory?> GetByNameAsync(string name);

    Task AddAsync(ProductCategory category);

    Task UpdateAsync(ProductCategory category);

    Task SaveChangesAsync();
}
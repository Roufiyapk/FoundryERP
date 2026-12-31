using BusinessService.Application.Interfaces;
using BusinessService.Domain.Entities;
using BusinessService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BusinessService.Infrastructure.Repositories;

public class ProductCategoryRepository : IProductCategoryRepository
{
    private readonly BusinessDbContext _context;

    public ProductCategoryRepository(BusinessDbContext context)
    {
        _context = context;
    }

    // Get all categories (including inactive, excluding deleted)
    public async Task<List<ProductCategory>> GetAllAsync()
    {
        return await _context.ProductCategories
            .AsNoTracking()
            .Where(c => !c.IsDeleted)
            .OrderBy(c => c.Name)
            .ToListAsync();
    }

    // Get category by ID 
    public async Task<ProductCategory?> GetByIdAsync(Guid id)
    {
        return await _context.ProductCategories
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    // Get category by name
    public async Task<ProductCategory?> GetByNameAsync(string name)
    {
        return await _context.ProductCategories
            .FirstOrDefaultAsync(c => c.Name == name);
    }

    // Add category
    public async Task AddAsync(ProductCategory category)
    {
        await _context.ProductCategories.AddAsync(category);
    }

    // Update category
    public Task UpdateAsync(ProductCategory category)
    {
        _context.ProductCategories.Update(category);
        return Task.CompletedTask;
    }

    // Save changes
    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
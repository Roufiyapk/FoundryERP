
using BusinessService.Application.Interfaces.Repositories;
using BusinessService.Domain.Entities;
using BusinessService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BusinessService.Infrastructure.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly BusinessDbContext _context;

    public ProductRepository(BusinessDbContext context)
    {
        _context = context;
    }

    // Get all 
    public async Task<List<Product>> GetAllAsync()
    {
        return await _context.Products
            .Include(p => p.Category)
            .Where(p => !p.IsDeleted)
            .AsNoTracking()
            .ToListAsync();
    }

    // Get product by ID 
    public async Task<Product?> GetByIdAsync(Guid id)
    {
        return await _context.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    // Get product by SKU 
    public async Task<Product?> GetBySkuAsync(string sku)
    {
        return await _context.Products
            .FirstOrDefaultAsync(p =>
                p.SKU == sku && !p.IsDeleted);
    }

    // Add product
    public async Task AddAsync(Product product)
    {
        await _context.Products.AddAsync(product);
    }

    // Update product
    public Task UpdateAsync(Product product)
    {
        _context.Products.Update(product);
        return Task.CompletedTask;
    }

    // Save changes
    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}

using BusinessService.Application.Interfaces.Repositories;
using BusinessService.Domain.Entities;
using BusinessService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BusinessService.Infrastructure.Repositories;

public class SupplierRepository : ISupplierRepository
{
    private readonly BusinessDbContext _context;

    public SupplierRepository(BusinessDbContext context)
    {
        _context = context;
    }

    // Get suppliers
    public async Task<List<Supplier>> GetAllAsync()
    {
        return await _context.Suppliers
            .AsNoTracking()
            .OrderBy(s => s.Name)
            .ToListAsync();
    }

    // Get supplier
    public async Task<Supplier?> GetByIdAsync(Guid id)
    {
        return await _context.Suppliers
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    // Get code
    public async Task<Supplier?> GetByCodeAsync(string supplierCode)
    {
        return await _context.Suppliers
            .FirstOrDefaultAsync(s => s.SupplierCode == supplierCode);
    }

    // Add supplier
    public async Task AddAsync(Supplier supplier)
    {
        await _context.Suppliers.AddAsync(supplier);
    }

    // Save changes
    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
using BusinessService.Domain.Entities;

namespace BusinessService.Application.Interfaces.Repositories;

public interface ISupplierRepository
{
    Task<List<Supplier>> GetAllAsync();

    Task<Supplier?> GetByIdAsync(Guid id);

    Task<Supplier?> GetByCodeAsync(string supplierCode);

    Task AddAsync(Supplier supplier);

    Task SaveChangesAsync();
}
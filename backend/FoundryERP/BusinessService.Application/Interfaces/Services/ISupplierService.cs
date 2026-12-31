using BusinessService.Application.DTOs.Suppliers;

namespace BusinessService.Application.Interfaces.Services;

public interface ISupplierService
{
    Task<List<SupplierResponse>> GetAllAsync();

    Task<SupplierResponse?> GetByIdAsync(Guid id);

    Task<SupplierResponse> CreateAsync(
        CreateSupplierRequest request);

    Task<bool> UpdateAsync(
        Guid id,
        UpdateSupplierRequest request);

    Task<bool> ActivateAsync(Guid id);

    Task<bool> DeactivateAsync(Guid id);
}
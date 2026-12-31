using BusinessService.Application.DTOs.Suppliers;
using BusinessService.Application.Interfaces.Repositories;
using BusinessService.Application.Interfaces.Services;
using BusinessService.Domain.Entities;

namespace BusinessService.Application.Services.Suppliers;

public class SupplierService : ISupplierService
{
    private readonly ISupplierRepository _supplierRepository;

    public SupplierService(
        ISupplierRepository supplierRepository)
    {
        _supplierRepository = supplierRepository;
    }

    // Get suppliers
    public async Task<List<SupplierResponse>> GetAllAsync()
    {
        var suppliers = await _supplierRepository.GetAllAsync();

        return suppliers.Select(MapToResponse).ToList();
    }

    // Get supplier
    public async Task<SupplierResponse?> GetByIdAsync(Guid id)
    {
        var supplier = await _supplierRepository.GetByIdAsync(id);

        return supplier == null
            ? null
            : MapToResponse(supplier);
    }

    // Create supplier
    public async Task<SupplierResponse> CreateAsync(
        CreateSupplierRequest request)
    {
        var supplierCode = request.SupplierCode
            .Trim()
            .ToUpperInvariant();

        var existingSupplier =
            await _supplierRepository.GetByCodeAsync(supplierCode);

        if (existingSupplier != null)
        {
            throw new InvalidOperationException(
                "Supplier code already exists.");
        }

        var supplier = new Supplier
        {
            Id = Guid.NewGuid(),
            SupplierCode = supplierCode,
            Name = request.Name.Trim(),
            ContactPerson = Normalize(request.ContactPerson),
            Email = Normalize(request.Email),
            PhoneNumber = Normalize(request.PhoneNumber),
            Address = Normalize(request.Address),
            TaxRegistrationNumber =
                Normalize(request.TaxRegistrationNumber),
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await _supplierRepository.AddAsync(supplier);

        await _supplierRepository.SaveChangesAsync();

        return MapToResponse(supplier);
    }

    // Update supplier
    public async Task<bool> UpdateAsync(
        Guid id,
        UpdateSupplierRequest request)
    {
        var supplier =
            await _supplierRepository.GetByIdAsync(id);

        if (supplier == null)
            return false;

        supplier.Name = request.Name.Trim();
        supplier.ContactPerson = Normalize(request.ContactPerson);
        supplier.Email = Normalize(request.Email);
        supplier.PhoneNumber = Normalize(request.PhoneNumber);
        supplier.Address = Normalize(request.Address);
        supplier.TaxRegistrationNumber =
            Normalize(request.TaxRegistrationNumber);
        supplier.UpdatedAt = DateTime.UtcNow;

        await _supplierRepository.SaveChangesAsync();

        return true;
    }

    // Activate supplier
    public async Task<bool> ActivateAsync(Guid id)
    {
        var supplier =
            await _supplierRepository.GetByIdAsync(id);

        if (supplier == null)
            return false;

        supplier.IsActive = true;
        supplier.UpdatedAt = DateTime.UtcNow;

        await _supplierRepository.SaveChangesAsync();

        return true;
    }

    // Deactivate supplier
    public async Task<bool> DeactivateAsync(Guid id)
    {
        var supplier =
            await _supplierRepository.GetByIdAsync(id);

        if (supplier == null)
            return false;

        supplier.IsActive = false;
        supplier.UpdatedAt = DateTime.UtcNow;

        await _supplierRepository.SaveChangesAsync();

        return true;
    }

    // Normalize text
    private static string? Normalize(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }

    // Map response
    private static SupplierResponse MapToResponse(Supplier supplier)
    {
        return new SupplierResponse
        {
            Id = supplier.Id,
            SupplierCode = supplier.SupplierCode,
            Name = supplier.Name,
            ContactPerson = supplier.ContactPerson,
            Email = supplier.Email,
            PhoneNumber = supplier.PhoneNumber,
            Address = supplier.Address,
            TaxRegistrationNumber = supplier.TaxRegistrationNumber,
            IsActive = supplier.IsActive,
            CreatedAt = supplier.CreatedAt,
            UpdatedAt = supplier.UpdatedAt
        };
    }
}
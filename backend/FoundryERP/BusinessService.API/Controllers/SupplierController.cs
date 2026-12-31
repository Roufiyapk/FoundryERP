using BusinessService.Application.DTOs.Suppliers;
using BusinessService.Application.Interfaces.Services;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BusinessService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "CompanyAdmin,PurchaseManager")]
public class SupplierController : ControllerBase
{
    private readonly ISupplierService _supplierService;

    private readonly IValidator<CreateSupplierRequest> _createValidator;

    private readonly IValidator<UpdateSupplierRequest> _updateValidator;

    public SupplierController(
        ISupplierService supplierService,
        IValidator<CreateSupplierRequest> createValidator,
        IValidator<UpdateSupplierRequest> updateValidator)
    {
        _supplierService = supplierService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    // Get suppliers
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var suppliers = await _supplierService.GetAllAsync();

        return Ok(suppliers);
    }

    // Get supplier
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var supplier = await _supplierService.GetByIdAsync(id);

        if (supplier == null)
            return NotFound(new
            {
                message = "Supplier not found."
            });

        return Ok(supplier);
    }

    // Create supplier
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateSupplierRequest request)
    {
        var validationResult =
            await _createValidator.ValidateAsync(request);

        if (!validationResult.IsValid)
        {
            foreach (var error in validationResult.Errors)
            {
                ModelState.AddModelError(
                    error.PropertyName,
                    error.ErrorMessage);
            }

            return ValidationProblem(ModelState);
        }

        try
        {
            var supplier =
                await _supplierService.CreateAsync(request);

            return CreatedAtAction(
                nameof(GetById),
                new { id = supplier.Id },
                supplier);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    // Update supplier
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateSupplierRequest request)
    {
        var validationResult =
            await _updateValidator.ValidateAsync(request);

        if (!validationResult.IsValid)
        {
            foreach (var error in validationResult.Errors)
            {
                ModelState.AddModelError(
                    error.PropertyName,
                    error.ErrorMessage);
            }

            return ValidationProblem(ModelState);
        }

        var result =
            await _supplierService.UpdateAsync(id, request);

        if (!result)
            return NotFound(new
            {
                message = "Supplier not found."
            });

        return NoContent();
    }

    // Activate supplier
    [HttpPatch("{id:guid}/activate")]
    public async Task<IActionResult> Activate(Guid id)
    {
        var result =
            await _supplierService.ActivateAsync(id);

        if (!result)
            return NotFound(new
            {
                message = "Supplier not found."
            });

        return Ok(new
        {
            message = "Supplier activated successfully."
        });
    }

    // Deactivate supplier
    [HttpPatch("{id:guid}/deactivate")]
    public async Task<IActionResult> Deactivate(Guid id)
    {
        var result =
            await _supplierService.DeactivateAsync(id);

        if (!result)
            return NotFound(new
            {
                message = "Supplier not found."
            });

        return Ok(new
        {
            message = "Supplier deactivated successfully."
        });
    }
}
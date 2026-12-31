using BusinessService.Application.DTOs.Categories;
using BusinessService.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BusinessService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProductCategoryController : ControllerBase
{
    private readonly IProductCategoryService _service;

    public ProductCategoryController(
        IProductCategoryService service)
    {
        _service = service;
    }

    // Get all categories
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var categories = await _service.GetAllAsync();

        return Ok(categories);
    }

    // Get category by ID
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var category = await _service.GetByIdAsync(id);

        if (category is null || category.IsDeleted)
            return NotFound(new
            {
                message = "Category not found."
            });

        return Ok(category);
    }

    // Create category
    [HttpPost]
    [Authorize(Roles = "CompanyAdmin")]
    public async Task<IActionResult> Create(
        CreateCategoryRequest request)
    {
        try
        {
            var category = await _service.CreateAsync(request);

            return CreatedAtAction(
                nameof(GetById),
                new { id = category.Id },
                category);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    // Update category
    [HttpPut("{id:guid}")]
    [Authorize(Roles = "CompanyAdmin")]
    public async Task<IActionResult> Update(
        Guid id,
        UpdateCategoryRequest request)
    {
        try
        {
            var result = await _service.UpdateAsync(id, request);

            if (!result)
                return NotFound(new
                {
                    message = "Category not found."
                });

            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    // Activate category
    [HttpPatch("{id:guid}/activate")]
    [Authorize(Roles = "CompanyAdmin")]
    public async Task<IActionResult> Activate(Guid id)
    {
        var result = await _service.ActivateAsync(id);

        if (!result)
            return BadRequest(new
            {
                message = "Category not found, already active, or archived."
            });

        return Ok(new
        {
            message = "Category activated successfully."
        });
    }

    // Deactivate category
    [HttpPatch("{id:guid}/deactivate")]
    [Authorize(Roles = "CompanyAdmin")]
    public async Task<IActionResult> Deactivate(Guid id)
    {
        var result = await _service.DeactivateAsync(id);

        if (!result)
            return BadRequest(new
            {
                message = "Category not found, already inactive, or archived."
            });

        return Ok(new
        {
            message = "Category deactivated successfully."
        });
    }

    // Soft delete category
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "CompanyAdmin")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _service.DeleteAsync(id);

        if (!result)
            return NotFound(new
            {
                message = "Category not found or already archived."
            });

        return Ok(new
        {
            message = "Category archived successfully."
        });
    }

    // Restore category
    [HttpPatch("{id:guid}/restore")]
    [Authorize(Roles = "CompanyAdmin")]
    public async Task<IActionResult> Restore(Guid id)
    {
        var result = await _service.RestoreAsync(id);

        if (!result)
            return BadRequest(new
            {
                message = "Category not found or not archived."
            });

        return Ok(new
        {
            message = "Category restored successfully. It remains inactive."
        });
    }
}
using BusinessService.Application.DTOs.Suppliers;
using BusinessService.Application.Interfaces.Services;
using BusinessService.Application.Services.Products;
using BusinessService.Application.Services.Suppliers;
using BusinessService.Application.Validators.Suppliers;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace BusinessService.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        services.AddScoped<IProductService, ProductService>();

        services.AddScoped<IProductCategoryService, ProductCategoryService>();

        services.AddScoped<ISupplierService, SupplierService>();

        services.AddScoped<
            IValidator<CreateSupplierRequest>,
            CreateSupplierRequestValidator>();

        services.AddScoped<
            IValidator<UpdateSupplierRequest>,
            UpdateSupplierRequestValidator>();

        return services;
    }
}
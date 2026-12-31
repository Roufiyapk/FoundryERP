using BusinessService.Application.DTOs.Suppliers;
using FluentValidation;

namespace BusinessService.Application.Validators.Suppliers;

public class UpdateSupplierRequestValidator : AbstractValidator<UpdateSupplierRequest>
{
    public UpdateSupplierRequestValidator()
    {
        RuleFor(s => s.Name)
            .NotEmpty()
            .WithMessage("Supplier name is required.")
            .MaximumLength(150);

        RuleFor(s => s.ContactPerson)
            .MaximumLength(100);

        RuleFor(s => s.Email)
            .MaximumLength(254)
            .EmailAddress()
            .When(s => !string.IsNullOrWhiteSpace(s.Email))
            .WithMessage("Invalid email address.");

        RuleFor(s => s.PhoneNumber)
            .MaximumLength(20);

        RuleFor(s => s.Address)
            .MaximumLength(500);

        RuleFor(s => s.TaxRegistrationNumber)
            .MaximumLength(50);
    }
}
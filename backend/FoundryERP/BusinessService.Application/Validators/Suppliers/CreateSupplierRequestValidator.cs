using BusinessService.Application.DTOs.Suppliers;
using FluentValidation;

namespace BusinessService.Application.Validators.Suppliers;

public class CreateSupplierRequestValidator
    : AbstractValidator<CreateSupplierRequest>
{
    public CreateSupplierRequestValidator()
    {
        RuleFor(s => s.SupplierCode)
            .NotEmpty()
            .WithMessage("Supplier code is required.")
            .MaximumLength(50);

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
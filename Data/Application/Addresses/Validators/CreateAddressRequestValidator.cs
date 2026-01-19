using CltTest.Models;
using FluentValidation;

namespace CltTest.Application.Addresses.Validators;

public class CreateAddressRequestValidator
    : AbstractValidator<CreateAddressRequest>
{
    public CreateAddressRequestValidator()
    {
        RuleFor(x => x.Street).NotEmpty().MaximumLength(200);
        RuleFor(x => x.City).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Country).NotEmpty().MaximumLength(100);
        RuleFor(x => x.ZipCode).MaximumLength(20);
    }
}
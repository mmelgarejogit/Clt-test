using CltTest.Models;
using FluentValidation;

namespace CltTest.Application.Currency.Validators;

public class ConvertCurrencyRequestValidator : AbstractValidator<ConvertCurrencyRequest>
{
    public ConvertCurrencyRequestValidator()
    {
        RuleFor(x => x.FromCurrencyCode).NotEmpty().MaximumLength(20);
        RuleFor(x => x.ToCurrencyCode).NotEmpty().MaximumLength(20);
        RuleFor(x => x.Amount).GreaterThan(0);
    }
}
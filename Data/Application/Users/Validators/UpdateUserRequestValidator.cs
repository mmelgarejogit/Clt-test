using CltTest.Models;
using FluentValidation;

namespace CltTest.Application.Users.Validators;

public class UpdateUserRequestValidator : AbstractValidator<UpdateUserRequest>
{
    public UpdateUserRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().MaximumLength(150);

        RuleFor(x => x.Email)
            .NotEmpty().EmailAddress().MaximumLength(200);
    }
}
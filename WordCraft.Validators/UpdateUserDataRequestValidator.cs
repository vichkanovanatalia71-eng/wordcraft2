using FluentValidation;
using WordCraft.Models.Users;

namespace WordCraft.Validators;

public class UpdateUserDataRequestValidator : AbstractValidator<UpdateUserDataRequest>
{
    public UpdateUserDataRequestValidator()
    {
        RuleFor(x => x.UserName)
            .NotEmpty()
            .WithMessage("UserName is required.")
            .Length(1, 256)
            .WithMessage("UserName name length must be between 1 and 256 characters.")
            .Matches(@"^[^\d]*$")
            .WithMessage("UserName cannot contain digits.")
            .Matches("^[^\"\"!@$%^&*(){}:;<>,.?/+_=|~\\\\]*$")
            .WithMessage("UserName cannot contain characters instead of ',-` and whitespace.");

        RuleFor(x => x.Phone)
            .NotEmpty()
            .WithMessage("Phone number is required")
            .Matches(@"^[\+]?[(]?[0-9]{3}[)]?[-\s\.]?[0-9]{3}[-\s\.]?[0-9]{4,6}$")
            .WithMessage("Phone number is incorrect");
    }
}
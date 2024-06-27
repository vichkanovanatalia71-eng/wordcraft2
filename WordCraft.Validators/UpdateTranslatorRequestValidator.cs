using FluentValidation;
using WordCraft.Models.Admin;

namespace WordCraft.Validators;

public class UpdateTranslatorRequestValidator : AbstractValidator<UpdateTranslatorRequest>
{
    public UpdateTranslatorRequestValidator()
    {
        RuleFor(x => x.UserData.Email)
            .NotEmpty()
            .WithMessage("Email is required.")
            .EmailAddress()
            .WithMessage("Email is incorrect.")
            .Length(5, 255)
            .WithMessage("Email length must be between 5 and 50 characters.")
            .Matches(@"^(?!.*(\.\.|-{2,}))[A-Za-z0-9\.\-+]+@[A-Za-z0-9\.\-]+\.[A-Za-z]{2,}$")
            .WithMessage("Email is incorrect.");
        
        RuleFor(x => x.UserData.UserName)
            .NotEmpty()
            .WithMessage("UserName is required.")
            .Length(1, 256)
            .WithMessage("UserName name length must be between 1 and 256 characters.")
            .Matches(@"^[^\d]*$")
            .WithMessage("UserName cannot contain digits.")
            .Matches("^[^\"\"!@$%^&*(){}:;<>,.?/+_=|~\\\\]*$")
            .WithMessage("UserName cannot contain characters instead of ',-` and whitespace.");
    }
}
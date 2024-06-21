using FluentValidation;
using WordCraft.Models.Auth;

namespace WordCraft.Validators;

public class SignUpUserRequestValidator : AbstractValidator<SignUpUserRequest>
{

    public SignUpUserRequestValidator()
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
    
        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage("Email is required.")
            .EmailAddress()
            .WithMessage("Email is incorrect.")
            .Length(5, 255)
            .WithMessage("Email length must be between 5 and 50 characters.")
            .Matches(@"^(?!.*(\.\.|-{2,}))[A-Za-z0-9\.\-+]+@[A-Za-z0-9\.\-]+\.[A-Za-z]{2,}$")
            .WithMessage("Email is incorrect.");

        RuleFor(x => x.Password)
            .NotEmpty()
            .WithMessage("Password is required.")
            .Length(8, 50)
            .WithMessage("Password length must be between 8 and 50 characters.")
            .Matches("[A-Za-z]+")
            .WithMessage("Password must contain one or more letters.")
            .Matches(@"\d")
            .WithMessage("Password must contain one or more digits.")
            .Matches("^[^£# “”]*$")
            .WithMessage("Password must not contain the following characters £ # “” or spaces.");

        RuleFor(x => x.Phone)
            .NotEmpty()
            .WithMessage("Phone number is required")
            .Matches(@"^[\+]?[(]?[0-9]{3}[)]?[-\s\.]?[0-9]{3}[-\s\.]?[0-9]{4,6}$")
            .WithMessage("Phone number is incorrect");
    }
}

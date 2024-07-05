using FluentValidation;
using WordCraft.Models.Users;

namespace WordCraft.Validators;

public class UpdatePasswordRequestValidator : AbstractValidator<UpdatePasswordRequest>
{
    public UpdatePasswordRequestValidator()
    {
        RuleFor(x => x.NewPassword)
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
    }
}
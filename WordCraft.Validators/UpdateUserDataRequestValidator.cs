using FluentValidation;
using WordCraft.Models.Users;

namespace WordCraft.Validators;

public class UpdateUserDataRequestValidator : AbstractValidator<UpdateUserDataRequest>
{
    public UpdateUserDataRequestValidator()
    {
        RuleFor(x => x.UserName)
            .NotEmpty()
            .WithMessage("Ім'я користувача є обов'язковим.")
            .Length(1, 256)
            .WithMessage("Довжина імені користувача має бути від 1 до 256 символів.")
            .Matches(@"^[^\d]*$")
            .WithMessage("Ім'я користувача не може містити цифр.")
            .Matches("^[^\"\"!@$%^&*(){}:;<>,.?/+_=|~\\\\]*$")
            .WithMessage("Ім'я користувача не може містити символи, окрім ',-` та пробілів.");

        RuleFor(x => x.Phone)
            .NotEmpty()
            .WithMessage("Номер телефону є обов'язковим.")
            .Matches(@"^[\+]?[(]?[0-9]{3}[)]?[-\s\.]?[0-9]{3}[-\s\.]?[0-9]{4,6}$")
            .WithMessage("Номер телефону введено некоректно.");
    }
}
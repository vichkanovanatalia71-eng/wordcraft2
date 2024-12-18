using FluentValidation;
using WordCraft.Models.Admin;

namespace WordCraft.Validators;

public class UpdateTranslatorRequestValidator : AbstractValidator<UpdateTranslatorRequest>
{
    public UpdateTranslatorRequestValidator()
    {
        RuleFor(x => x.UserData.Email)
            .NotEmpty()
            .WithMessage("Електронна пошта є обов'язковою.")
            .EmailAddress()
            .WithMessage("Електронна пошта введена некоректно.")
            .Length(5, 255)
            .WithMessage("Довжина електронної пошти має бути від 5 до 50 символів.")
            .Matches(@"^(?!.*(\.\.|-{2,}))[A-Za-z0-9\.\-+]+@[A-Za-z0-9\.\-]+\.[A-Za-z]{2,}$")
            .WithMessage("Електронна пошта введена некоректно.");

        RuleFor(x => x.UserData.UserName)
            .NotEmpty()
            .WithMessage("Ім'я користувача є обов'язковим.")
            .Length(1, 256)
            .WithMessage("Довжина імені користувача має бути від 1 до 256 символів.")
            .Matches(@"^[^\d]*$")
            .WithMessage("Ім'я користувача не може містити цифр.")
            .Matches("^[^\"\"!@$%^&*(){}:;<>,.?/+_=|~\\\\]*$")
            .WithMessage("Ім'я користувача не може містити символи, окрім ',-` та пробілів.");
    }
}
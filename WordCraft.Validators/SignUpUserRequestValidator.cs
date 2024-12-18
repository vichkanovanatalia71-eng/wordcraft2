using FluentValidation;
using WordCraft.Models.Auth;

namespace WordCraft.Validators;

public class SignUpUserRequestValidator : AbstractValidator<SignUpUserRequest>
{

    public SignUpUserRequestValidator()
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
        
        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage("Електронна пошта є обов'язковою.")
            .EmailAddress()
            .WithMessage("Електронна пошта введена некоректно.")
            .Length(5, 255)
            .WithMessage("Довжина електронної пошти має бути від 5 до 50 символів.")
            .Matches(@"^(?!.*(\.\.|-{2,}))[A-Za-z0-9._\-+]+@[A-Za-z0-9._\-]+\.[A-Za-z]{2,}$")
            .WithMessage("Електронна пошта введена некоректно.");

        RuleFor(x => x.Password)
            .NotEmpty()
            .WithMessage("Пароль є обов'язковим.")
            .Length(8, 50)
            .WithMessage("Довжина пароля має бути від 8 до 50 символів.")
            .Matches("[A-Za-z]+")
            .WithMessage("Пароль має містити одну або більше літер.")
            .Matches(@"\d")
            .WithMessage("Пароль має містити одну або більше цифр.")
            .Matches("^[^£# “”]*$")
            .WithMessage("Пароль не повинен містити наступні символи: £, #, “” або пробіли.");

        RuleFor(x => x.Phone)
            .NotEmpty()
            .WithMessage("Номер телефону є обов'язковим.")
            .Matches(@"^[\+]?[(]?[0-9]{3}[)]?[-\s\.]?[0-9]{3}[-\s\.]?[0-9]{4,6}$")
            .WithMessage("Номер телефону введено некоректно.");
    }
}

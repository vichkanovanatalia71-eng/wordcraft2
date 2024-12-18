using FluentValidation;
using WordCraft.Models.Auth;

namespace WordCraft.Validators;

public class ResetPasswordValidator : AbstractValidator<ResetPasswordRequest>
{
    public ResetPasswordValidator()
    {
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
    }
}

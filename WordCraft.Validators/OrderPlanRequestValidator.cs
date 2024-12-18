using FluentValidation;
using WordCraft.Models.UserPlans;

namespace WordCraft.Validators;

public class OrderPlanRequestValidator : AbstractValidator<OrderPlanRequest>
{
    public OrderPlanRequestValidator()
    {
        RuleFor(s => s.Edrpou)
            .MaximumLength(20);

        RuleFor(s => s.DirectorPosition)
            .MaximumLength(50);

        RuleFor(s => s.UserName)
            .MaximumLength(256);

        RuleFor(s => s.Name)
            .MaximumLength(256);

        RuleFor(s => s.IBAN)
            .MaximumLength(50);
        
        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage("Електронна пошта є обов'язковою.")
            .EmailAddress()
            .WithMessage("Електронна пошта введена некоректно.")
            .Length(5, 255)
            .WithMessage("Довжина електронної пошти має бути від 5 до 50 символів.")
            .Matches(@"^(?!.*(\.\.|-{2,}))[A-Za-z0-9._\-+]+@[A-Za-z0-9._\-]+\.[A-Za-z]{2,}$")
            .WithMessage("Електронна пошта введена некоректно.");
    }
}
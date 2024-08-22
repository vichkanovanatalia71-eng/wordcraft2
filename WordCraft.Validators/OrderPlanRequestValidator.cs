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
            .WithMessage("Email is required.")
            .EmailAddress()
            .WithMessage("Email is incorrect.")
            .Length(5, 255)
            .WithMessage("Email length must be between 5 and 50 characters.")
            .Matches(@"^(?!.*(\.\.|-{2,}))[A-Za-z0-9\.\-+]+@[A-Za-z0-9\.\-]+\.[A-Za-z]{2,}$")
            .WithMessage("Email is incorrect.");
    }
}
using FluentValidation;
using WordCraft.Models.Admin;

namespace WordCraft.Validators;

public class AddCompanyRequestValidator : AbstractValidator<AddCompanyRequest>
{
    public AddCompanyRequestValidator()
    {
        RuleFor(s => s.Edrpou)
            .MaximumLength(20);

        RuleFor(s => s.DirectorPosition)
            .MaximumLength(50);

        RuleFor(s => s.UserData.UserName)
            .MaximumLength(256);

        RuleFor(s => s.Website)
            .MaximumLength(256);

        RuleFor(s => s.IBAN)
            .MaximumLength(50);
    }
}
using FluentValidation;
using WordCraft.Models.Admin;

namespace WordCraft.Validators;

public class UpdateCompanyRequestValidator : AbstractValidator<UpdateCompanyRequest>
{
    public UpdateCompanyRequestValidator()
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
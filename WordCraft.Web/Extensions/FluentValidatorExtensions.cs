using FluentValidation;
using FluentValidation.AspNetCore;
using WordCraft.Models.Admin;
using WordCraft.Models.Auth;
using WordCraft.Models.Users;
using WordCraft.Validators;

namespace WordCraft.Web.Extensions;

public static class FluentValidatorExtensions
{
    public static void AddFluentValidator(this IServiceCollection service)
    {
        service.AddFluentValidationAutoValidation();
        service.AddFluentValidationClientsideAdapters();
        
        service.AddScoped<IValidator<SignUpUserRequest>, SignUpUserRequestValidator>();
        service.AddScoped<IValidator<ResetPasswordRequest>, ResetPasswordValidator>();
        service.AddScoped<IValidator<UpdateTranslatorRequest>, UpdateTranslatorRequestValidator>();
        service.AddScoped<IValidator<AddTranslatorRequest>, AddTranslatorRequestValidator>();
        service.AddScoped<IValidator<UpdatePasswordRequest>, UpdatePasswordRequestValidator>();
        service.AddScoped<IValidator<UpdateUserDataRequest>, UpdateUserDataRequestValidator>();
        service.AddScoped<IValidator<UpdateCompanyRequest>, UpdateCompanyRequestValidator>();
        service.AddScoped<IValidator<AddCompanyRequest>, AddCompanyRequestValidator>();
    }
}

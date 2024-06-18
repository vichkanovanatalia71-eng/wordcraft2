using FluentValidation;
using FluentValidation.AspNetCore;
using WordCraft.Models.Auth;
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
    }
}

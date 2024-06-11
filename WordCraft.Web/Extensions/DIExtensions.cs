using WordCraft.Auth.Services;
using WordCraft.Data.Access.Repositories;
using WordCraft.Mailer.Services;

namespace WordCraft.Web.Extensions;

public static class DIExtensions
{
    public static void AddDI(this IServiceCollection service)
    {
        // Services
        service.AddTransient<IAuthService, AuthService>();
        service.AddTransient<IMailerService, MailService>();
        
        // Repositories
        service.AddTransient<IUserRepository, UserRepository>();
        service.AddTransient<IUserRoleRepository, UserRoleRepository>();
    }
}

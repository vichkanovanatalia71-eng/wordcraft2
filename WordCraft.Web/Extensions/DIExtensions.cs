using WordCraft.Auth.Services;
using WordCraft.Data.Access.Repositories;

namespace WordCraft.Web.Extensions;

public static class DIExtensions
{
    public static void AddDI(this IServiceCollection service)
    {
        // Services
        service.AddTransient<IAuthService, AuthService>();
        
        // Repositories
        service.AddTransient<IUserRepository, UserRepository>();
        service.AddTransient<IUserRoleRepository, UserRoleRepository>();
    }
}

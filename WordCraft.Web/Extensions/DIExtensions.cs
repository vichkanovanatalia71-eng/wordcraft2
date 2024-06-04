using WordCraft.Auth.Services;
using WordCraft.Interfaces.Services;

namespace WordCraft.Web.Extensions;

public static class DIExtensions
{
    public static void AddDI(this IServiceCollection service)
    {
        // Services
        service.AddTransient<IAuthService, AuthService>();
    }
}

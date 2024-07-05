using WordCraft.Auth.Services;
using WordCraft.Data.Access.Repositories.Orders;
using WordCraft.Data.Access.Repositories.Users;
using WordCraft.Data.Access.Repositories.WorkSchedules;
using WordCraft.Mailer.Services;
using WordCraft.Orders.Services;
using WordCraft.Storage.Services;
using WordCraft.Users.Services;

namespace WordCraft.Web.Extensions;

public static class DIExtensions
{
    public static void AddDI(this IServiceCollection service)
    {
        // Services
        service.AddTransient<IAuthService, AuthService>();
        service.AddTransient<IMailerService, MailService>();
        service.AddTransient<IUserFilesService, UserFilesService>();
        service.AddTransient<IUserService, UserService>();
        service.AddTransient<IBucketService, BucketService>();
        service.AddTransient<IUserWorkScheduleService, UserWorkScheduleService>();
        service.AddTransient<IOrderService, OrderService>();
        
        // Repositories
        service.AddTransient<IUserRepository, UserRepository>();
        service.AddTransient<IUserRoleRepository, UserRoleRepository>();
        service.AddTransient<IUserFilesRepository, UserFilesRepository>();
        service.AddTransient<IUserWorkScheduleRepository, UserWorkScheduleRepository>();
        service.AddTransient<IOrderRepository, OrderRepository>();
    }
}

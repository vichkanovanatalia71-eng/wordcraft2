using WordCraft.Auth.Services;
using WordCraft.Companies.Services;
using WordCraft.Data.Access.Repositories.Calls;
using WordCraft.Data.Access.Repositories.Companies;
using WordCraft.Data.Access.Repositories.Notifications;
using WordCraft.Data.Access.Repositories.Orders;
using WordCraft.Data.Access.Repositories.Tags;
using WordCraft.Data.Access.Repositories.UserPlans;
using WordCraft.Data.Access.Repositories.Users;
using WordCraft.Data.Access.Repositories.WorkSchedules;
using WordCraft.Firebase.Services;
using WordCraft.Mailer.Services;
using WordCraft.Notifications.Services;
using WordCraft.Orders.Services;
using WordCraft.RabbitMq.Services;
using WordCraft.UserPlans.Services;
using WordCraft.Storage.Services;
using WordCraft.StreamIo.Services;
using WordCraft.Tags.Services;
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
        service.AddTransient<ICompanyService, CompanyService>();
        service.AddTransient<ITagService, TagService>();
        service.AddTransient<IDeviceTokenService, DeviceTokenService>();
        service.AddTransient<IPlanService, PlanService>();
        service.AddTransient<ITranslatorService, TranslatorService>();
        service.AddTransient<ICallHistoryService, CallHistoryService>();
        service.AddTransient<IRabbitMqService, RabbitMqService>();
        service.AddTransient<INotificationService, NotificationService>();
        service.AddTransient<IFirebaseService, FirebaseService>();
        
        // Repositories
        service.AddTransient<IUserRepository, UserRepository>();
        service.AddTransient<IUserRoleRepository, UserRoleRepository>();
        service.AddTransient<IUserFilesRepository, UserFilesRepository>();
        service.AddTransient<IUserWorkScheduleRepository, UserWorkScheduleRepository>();
        service.AddTransient<IOrderRepository, OrderRepository>();
        service.AddTransient<ICompanyUserRepository, CompanyUserRepository>();
        service.AddTransient<ICompanyRepository, CompanyRepository>();
        service.AddTransient<ITagRepository, TagRepository>();
        service.AddTransient<IUserDeviceTokenRepository, UserDeviceTokenRepository>();
        service.AddTransient<IPlanRequestRepository, PlanRequestRepository>();
        service.AddTransient<ITranslatorHistoryRepository, TranslatorHistoryRepository>();
        service.AddTransient<ICallsRepository, CallsRepository>();
        service.AddTransient<INotificationRepository, NotificationRepository>();
    }
}

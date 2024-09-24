using WordCraft.Data.Models.Notifications;

namespace WordCraft.Data.Access.Repositories.Notifications;

public interface INotificationRepository
{
    IQueryable<Notification> GetAllNotifications();
    IQueryable<Notification> GetNotificationById(Guid notificationId);
    Task AddNotificationAsync(Notification notification);

    Task UpdateNotificationAsync(Notification notification);
    Task RemoveNotificationAsync(Notification notification);
}
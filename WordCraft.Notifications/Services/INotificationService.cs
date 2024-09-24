using WordCraft.Extensions.Pagination;
using WordCraft.Models.Notification;
using WordCraft.Models.Notification.Dto;

namespace WordCraft.Notifications.Services;

public interface INotificationService
{
    Task<PaginatedList<NotificationDto>> GetNotificationListAsync(GetNotificationListRequest request);
    Task<NotificationDto> GetNotificationByIdAsync(Guid notificationId);
}
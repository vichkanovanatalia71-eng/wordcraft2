using WordCraft.Extensions.Pagination;
using WordCraft.Models.Notification;
using WordCraft.Models.Notification.Dto;
using WordCraft.Models.RabbitMq;

namespace WordCraft.Notifications.Services;

public interface INotificationService
{
    Task<NotificationDto> CreateNotificationAsync(NotificationDto notificationDto);
    Task<PaginatedList<NotificationDto>> GetNotificationListAsync(GetNotificationListRequest request);
    Task<NotificationDto> GetNotificationByIdAsync(GetNotificationIdRequest request);
    Task ArchiveNotificationAsync(GetNotificationIdRequest request);
    Task<NotificationDto> UpdateNotificationAsync(NotificationDto notificationDto);
    Task SendMessageAsync(RabbitMqMessage message);
}
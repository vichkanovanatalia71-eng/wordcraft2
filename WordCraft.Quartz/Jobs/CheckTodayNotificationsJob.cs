using Microsoft.EntityFrameworkCore;
using Quartz;
using WordCraft.Data.Access.Repositories.Notifications;
using WordCraft.Data.Access.Repositories.Orders;
using WordCraft.Models.RabbitMq;
using WordCraft.RabbitMq.Services;

namespace WordCraft.Quartz.Jobs;

[DisallowConcurrentExecution]
public class CheckTodayNotificationsJob : IJob
{
    private readonly IRabbitMqService _rabbitMqService;
    private readonly INotificationRepository _notificationRepository;
    private readonly IOrderRepository _orderRepository;

    public CheckTodayNotificationsJob(IRabbitMqService rabbitMqService, INotificationRepository notificationRepository,
        IOrderRepository orderRepository)
    {
        _rabbitMqService = rabbitMqService;
        _notificationRepository = notificationRepository;
        _orderRepository = orderRepository;
    }
    
    public async Task Execute(IJobExecutionContext context)
    {
        // clear current queue
        await _rabbitMqService.ClearDelayQueueAsync();
        
        var todayDate = DateTime.UtcNow.Date;

        // add notifications to queue for orders in 5 minutes before call
        var ordersQuery = _orderRepository.GetAllOrders().Where(o => !o.IsArchived && o.OrderDate.Date == todayDate);
        var orders = await ordersQuery.GroupBy(o => o.OrderDate).ToListAsync();

        foreach (var orderGroupedByDate in orders)
        {
            var user = new HashSet<Guid>();
            foreach (var order in orderGroupedByDate)
            {
                user.Add(order.UserId);
                user.Add(order.TranslatorId);
            }
            
            var orderMessageObj = new RabbitMqMessage
            {
                SendToUsersList = user.ToList(),
                Message = "5 minutes until a call",
                NotificationId = null
            };
            
            if (orderGroupedByDate.FirstOrDefault()!.OrderDate < DateTime.UtcNow.Add(TimeSpan.FromMinutes(-5)))
            {
                continue;
            }
            
            await _rabbitMqService.SendMessage(orderMessageObj,
                orderGroupedByDate.FirstOrDefault()!.OrderDate - DateTime.UtcNow.Add(TimeSpan.FromMinutes(-5)));
        }
        
        // add custom notifications to queue
        var notificationsQuery = _notificationRepository.GetAllNotifications()
            .Where(n => !n.IsArchived && 
                        ((!n.IsRecurring && n.StartDate.Date == todayDate && 
                          (n.EndDate == null || n.EndDate.Value.Date >= todayDate)) || 
                         (n.IsRecurring && n.StartDate.Date <= todayDate && 
                          (n.EndDate == null || n.EndDate.Value.Date >= todayDate))));
        var notifications = await notificationsQuery.ToListAsync();

        foreach (var notification in notifications)
        {
            var notificationMessageObj = new RabbitMqMessage
            {
                SendToUsersList = null,
                Message = notification.Message,
                NotificationId = notification.Id
            };
            
            var utcSendTime = DateTime.UtcNow.Date
                .AddHours(notification.SendTime.Hour)
                .AddMinutes(notification.SendTime.Minute)
                .AddSeconds(notification.SendTime.Second);
            
            await _rabbitMqService.SendMessage(notificationMessageObj, utcSendTime - DateTime.UtcNow);
        }
    }
}
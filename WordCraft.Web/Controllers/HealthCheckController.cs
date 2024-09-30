using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WordCraft.Data.Access.Repositories.Notifications;
using WordCraft.Data.Access.Repositories.Orders;
using WordCraft.Models.RabbitMq;
using WordCraft.RabbitMq.Services;

namespace WordCraft.Web.Controllers;

[ApiController]
[Route("[controller]")]
public class HealthCheckController : ControllerBase
{
    private readonly IRabbitMqService _rabbitMqService;
    private readonly INotificationRepository _notificationRepository;
    private readonly IOrderRepository _orderRepository;
    public HealthCheckController(IRabbitMqService rabbitMqService, INotificationRepository notificationRepository,
        IOrderRepository orderRepository)
    {
        _rabbitMqService = rabbitMqService;
        _notificationRepository = notificationRepository;
        _orderRepository = orderRepository;
    }
    
    /*[HttpGet]
    [Route("[Action]")]
    public async Task SSS()
    {
        var tst = new RabbitMqMessage()
        {
            SendToUsersList = null,
            Message = "Yeeees?",
            NotificationId = null
        };
        await _rabbitMqService.SendMessage(tst, TimeSpan.FromSeconds(10));
    }
    
    [HttpDelete]
    [Route("[Action]")]
    public async Task SSS2()
    {
        
        await _rabbitMqService.ClearDelayQueueAsync();
    }*/
    
    [HttpGet]
    public string Get()
    {
        return "It is alive";
    }
    
    [HttpGet("[action]")]
    [Authorize]
    public string GetForAuthorized()
    {
        return "It is alive and authorized";
    }
    
    /*[HttpGet("[action]")]
    [Authorize]
    public async Task<IActionResult> GetTodayNotifications()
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
        
        return Ok(notifications);
    }*/
}

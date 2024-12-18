using System.Linq.Expressions;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using WordCraft.Constants;
using WordCraft.Data.Access.Repositories.Notifications;
using WordCraft.Data.Access.Repositories.Users;
using WordCraft.Data.Models.Notifications;
using WordCraft.Exceptions.Exceptions;
using WordCraft.Extensions.Pagination;
using WordCraft.Firebase.Services;
using WordCraft.Models.Notification;
using WordCraft.Models.Notification.Dto;
using WordCraft.Models.RabbitMq;
using WordCraft.RabbitMq.Services;

namespace WordCraft.Notifications.Services;

public class NotificationService : INotificationService
{
    private readonly INotificationRepository _notificationRepository;
    private readonly IMapper _mapper;
    private readonly IRabbitMqService _rabbitMqService;
    private readonly IUserDeviceTokenRepository _userDeviceTokenRepository;
    private readonly IFirebaseService _firebaseService;

    public NotificationService(INotificationRepository notificationRepository, IMapper mapper, IRabbitMqService rabbitMqService,
        IUserDeviceTokenRepository userDeviceTokenRepository, IFirebaseService firebaseService)
    {
        _notificationRepository = notificationRepository;
        _mapper = mapper;
        _rabbitMqService = rabbitMqService;
        _userDeviceTokenRepository = userDeviceTokenRepository;
        _firebaseService = firebaseService;
    }

    public async Task<NotificationDto> CreateNotificationAsync(NotificationDto notificationDto)
    {
        var notification = _mapper.Map<Notification>(notificationDto);
        await _notificationRepository.AddNotificationAsync(notification);
            
        var createdNotification = await _notificationRepository.GetNotificationById(notification.Id).FirstOrDefaultAsync();
        var createdNotificationDto = _mapper.Map<NotificationDto>(createdNotification);
        
        
        if (notification.StartDate < CronJobStartAt.EndOfDay() && notification.SendTime.ToTimeSpan() > DateTime.UtcNow.TimeOfDay)
        {
            var rabbitMessage = new RabbitMqMessage()
            {
                Message = notification.Message,
                NotificationId = notification.Id
            };
            await _rabbitMqService.SendMessage(rabbitMessage, notification.SendTime.ToTimeSpan() - DateTime.UtcNow.TimeOfDay);
        }
        
        return createdNotificationDto;
    }

    public async Task<PaginatedList<NotificationDto>> GetNotificationListAsync(GetNotificationListRequest request)
    {
        var query = _notificationRepository.GetAllNotifications().Where(n => !n.IsArchived);

        if (request.NotificationType is not null)
        {
            query = query.Where(n => n.TypeId == request.NotificationType);
        }

        var currentTime = DateTime.UtcNow.TimeOfDay;
        query = request.IsFinished switch
        {
            true => query.Where(n => 
                (!n.IsRecurring && (n.StartDate.Date < DateTime.UtcNow.Date ||
                                    (n.StartDate.Date == DateTime.UtcNow.Date &&
                                     n.SendTime.ToTimeSpan() < currentTime))) 
                || (n.IsRecurring && n.EndDate != null && (n.EndDate < DateTime.UtcNow ||
                                                            n.EndDate.Value.Date == DateTime.UtcNow.Date &&
                                                            n.SendTime.ToTimeSpan() < currentTime))),
            false => query.Where(n =>
                (!n.IsRecurring && (n.StartDate.Date > DateTime.UtcNow.Date ||
                                    (n.StartDate.Date == DateTime.UtcNow.Date &&
                                     n.SendTime.ToTimeSpan() > currentTime))) 
                || (n.IsRecurring && (n.EndDate == null || n.EndDate > DateTime.UtcNow ||
                                                            (n.EndDate.Value.Date == DateTime.UtcNow.Date &&
                                                             n.SendTime.ToTimeSpan() > currentTime)))),
            _ => query
        };
        
        request.SearchString ??= "";
        query = query
            .Where(n => n.Name.ToLower().Contains(request.SearchString.ToLower()) 
                        || n.Name.ToLower().Contains(request.SearchString.ToLower()));

        if (!string.IsNullOrEmpty(request.OrderField))
        {
            var notificationMappings =
                new Dictionary<string, Expression<Func<Notification, object>>>(StringComparer.CurrentCultureIgnoreCase)
                {
                    { "name", n => n.Name },
                    { "sendTime", n => n.SendTime },
                    { "startDate", n => n.StartDate },
                    { "endDate", n => n.EndDate! }
                };
            if (notificationMappings.TryGetValue(request.OrderField, out var orderByExpression))
            {
                query = request.OrderDirection.Equals("DESC", StringComparison.CurrentCultureIgnoreCase)
                    ? query.OrderByDescending(orderByExpression)
                    : query.OrderBy(orderByExpression);
            }
        }

        var list = await query.ToPaginatedListAsync(request.PageIndex, request.PageSize);
        var mappedList = _mapper.Map<PaginatedList<NotificationDto>>(list);

        return mappedList;
    }

    public async Task<NotificationDto> GetNotificationByIdAsync(GetNotificationIdRequest request)
    {
        var notification = await _notificationRepository.GetNotificationById(request.NotificationId).FirstOrDefaultAsync();

        if (notification == null)
        {
            throw new BadRequestException("Не вірний notificationId", "9020");
        }

        return _mapper.Map<NotificationDto>(notification);
    }

    public async Task ArchiveNotificationAsync(GetNotificationIdRequest request)
    {
        var notification = await _notificationRepository.GetNotificationById(request.NotificationId).FirstOrDefaultAsync();

        if (notification == null)
        {
            throw new BadRequestException("Не вірний notificationId", "9021");
        }

        notification.IsArchived = true;

        await _notificationRepository.UpdateNotificationAsync(notification);
    }

    public async Task<NotificationDto> UpdateNotificationAsync(NotificationDto notificationDto)
    {
        if (notificationDto.Id == null)
        {
            throw new BadRequestException("NotificationId не може бути null", "9022");
        }
            
        var notification = await _notificationRepository.GetNotificationById((Guid)notificationDto.Id).FirstOrDefaultAsync();

        if (notification == null)
        {
            throw new BadRequestException("Не вірний notificationId", "9023");
        }

        notificationDto.Id = null;
        var newNotification = _mapper.Map<Notification>(notificationDto);
        newNotification.CreatedAt = notification.CreatedAt;

        await _notificationRepository.RemoveNotificationAsync(notification);
        await _notificationRepository.AddNotificationAsync(newNotification);
        
        if (notification.StartDate < CronJobStartAt.EndOfDay() && newNotification.SendTime.ToTimeSpan() > DateTime.UtcNow.TimeOfDay)
        {
            var rabbitMessage = new RabbitMqMessage()
            {
                Message = newNotification.Message,
                NotificationId = newNotification.Id
            };
            await _rabbitMqService.SendMessage(rabbitMessage, newNotification.SendTime.ToTimeSpan() - DateTime.UtcNow.TimeOfDay);
        }
            
        var createdNotification = await _notificationRepository.GetNotificationById(newNotification.Id).FirstOrDefaultAsync();
        var createdNotificationDto = _mapper.Map<NotificationDto>(createdNotification);
        
        return createdNotificationDto;
    }

    public async Task SendMessageAsync(RabbitMqMessage message)
    {
        var tokens = new List<string?>();
        if (message.NotificationId != null)
        {
            var notification = await _notificationRepository.GetNotificationById((Guid)message.NotificationId).FirstOrDefaultAsync();
            if (notification == null)
            {
                return;
            }

            tokens = await _userDeviceTokenRepository.GetAllUserDeviceToken()
                .Where(s => s.Token != null)
                .Select(s => s.Token)
                .ToListAsync();
            
        }
        else
        {
            if (message.SendToUsersList == null)
            {
                return;
            }

            tokens = await _userDeviceTokenRepository.GetAllUserDeviceTokenByUsers(message.SendToUsersList)
                .Where(s => s.Token != null)
                .Select(s => s.Token)
                .ToListAsync();
            
        }
        await _firebaseService.SendToFirebaseAsync(tokens!, message.Message);
    }
}

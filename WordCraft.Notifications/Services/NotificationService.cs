using System.Linq.Expressions;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using WordCraft.Constants;
using WordCraft.Data.Access.Repositories.Notifications;
using WordCraft.Data.Models.Notifications;
using WordCraft.Exceptions.Exceptions;
using WordCraft.Extensions.Pagination;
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

    public NotificationService(INotificationRepository notificationRepository, IMapper mapper, IRabbitMqService rabbitMqService)
    {
        _notificationRepository = notificationRepository;
        _mapper = mapper;
        _rabbitMqService = rabbitMqService;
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

        query = request.IsFinished switch
        {
            true => query.Where(n => n.EndDate != null && n.EndDate <= DateTime.UtcNow),
            false => query.Where(n => n.EndDate == null || n.EndDate >= DateTime.UtcNow),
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
            throw new BadRequestException("Wrong notification id", "9020");
        }

        return _mapper.Map<NotificationDto>(notification);
    }

    public async Task ArchiveNotificationAsync(GetNotificationIdRequest request)
    {
        var notification = await _notificationRepository.GetNotificationById(request.NotificationId).FirstOrDefaultAsync();

        if (notification == null)
        {
            throw new BadRequestException("Wrong notification id", "9021");
        }

        notification.IsArchived = true;

        await _notificationRepository.UpdateNotificationAsync(notification);
    }

    public async Task<NotificationDto> UpdateNotificationAsync(NotificationDto notificationDto)
    {
        if (notificationDto.Id == null)
        {
            throw new BadRequestException("Notification id could not be null", "9022");
        }
            
        var notification = await _notificationRepository.GetNotificationById((Guid)notificationDto.Id).FirstOrDefaultAsync();

        if (notification == null)
        {
            throw new BadRequestException("Wrong notification id", "9023");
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
}
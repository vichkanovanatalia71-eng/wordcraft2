using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WordCraft.Constants.Enums;
using WordCraft.Extensions;
using WordCraft.Extensions.Pagination;
using WordCraft.Models.Notification;
using WordCraft.Models.Notification.Dto;
using WordCraft.Notifications.Services;

namespace WordCraft.Web.Controllers;

[ApiController]
[Route("[controller]/[action]")]
public class NotificationController : ControllerBaseExtended
{
    private readonly INotificationService _notificationService;
    
    public NotificationController(INotificationService notificationService)
    {
        _notificationService = notificationService;
    }
    
    /// <summary>
    /// Gets a paginated list of notifications.
    /// </summary>
    /// <param name="request">The criteria for filtering and paging the notification list.</param>
    /// <returns>A paginated list of notification data.</returns>
    /// <response code="200">OK - The list of notifications was retrieved successfully.</response>
    /// <remarks>
    /// - Default page size is 10 and page index is 1.
    /// </remarks>
    [HttpPost]
    [Authorize(Roles = nameof(Roles.SuperAdmin) + "," + nameof(Roles.Admin))]
    [ProducesResponseType(typeof(PaginatedList<NotificationDto>),StatusCodes.Status200OK)]
    public async Task<IActionResult> GetNotificationsList([FromBody] GetNotificationListRequest request)
    {
        var notificationList = await _notificationService.GetNotificationListAsync(request);
        return Ok(notificationList);
    }
    
    /// <summary>
    /// Gets a notification by id.
    /// </summary>
    /// <param name="notificationId">The Identification of notification.</param>
    /// <returns>A notification data.</returns>
    /// <response code="200">OK - The notification was retrieved successfully.</response>
    [HttpGet]
    [Authorize(Roles = nameof(Roles.SuperAdmin) + "," + nameof(Roles.Admin))]
    [ProducesResponseType(typeof(NotificationDto),StatusCodes.Status200OK)]
    public async Task<IActionResult> GetNotificationById([FromQuery] Guid notificationId)
    {
        var notification = await _notificationService.GetNotificationByIdAsync(notificationId);
        return Ok(notification);
    }
}

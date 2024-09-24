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
    /// Create a notification.
    /// </summary>
    /// <param name="notificationDto">The data for creating notification.</param>
    /// <returns>A created notification.</returns>
    /// <response code="200">OK - The list of notifications was retrieved successfully.</response>
    /// <response code="404">Returns an error handler response when the user is not found </response>
    /// <response code="400">Bad request.</response>
    /// <remarks>
    /// Requires SuperAdmin or Admin role.
    /// </remarks>
    [HttpPost]
    [Authorize(Roles = nameof(Roles.SuperAdmin) + "," + nameof(Roles.Admin))]
    [ProducesResponseType(typeof(NotificationDto),StatusCodes.Status200OK)]
    public async Task<IActionResult> CreateNotification([FromBody] NotificationDto notificationDto)
    {
        var createdNotification = await _notificationService.CreateNotificationAsync(notificationDto);
        return Ok(createdNotification);
    }
    
    /// <summary>
    /// Gets a paginated list of notifications.
    /// </summary>
    /// <param name="request">The criteria for filtering and paging the notification list.</param>
    /// <returns>A paginated list of notification data.</returns>
    /// <response code="200">OK - The list of notifications was retrieved successfully.</response>
    /// <remarks>
    /// - Default page size is 10 and page index is 1.
    /// - Requires SuperAdmin or Admin role.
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
    /// <remarks>
    /// Requires SuperAdmin or Admin role.
    /// </remarks>
    [HttpGet]
    [Authorize(Roles = nameof(Roles.SuperAdmin) + "," + nameof(Roles.Admin))]
    [ProducesResponseType(typeof(NotificationDto),StatusCodes.Status200OK)]
    public async Task<IActionResult> GetNotificationById([FromQuery] GetNotificationIdRequest request)
    {
        var notification = await _notificationService.GetNotificationByIdAsync(request);
        return Ok(notification);
    }
    
    /// <summary>
    /// Archives a notification.
    /// </summary>
    /// <response code="200">OK - The notification was archived successfully.</response>
    /// <response code="400">BadRequest - The request data is invalid.</response>
    /// <remarks>
    /// Requires SuperAdmin or Admin role.
    /// </remarks>
    [HttpPatch]
    [Authorize(Roles = nameof(Roles.SuperAdmin) + "," + nameof(Roles.Admin))]
    public async Task<IActionResult> ArchiveNotification([FromBody] GetNotificationIdRequest request)
    {
        await _notificationService.ArchiveNotificationAsync(request);
        return Ok();
    }
    
    /// <summary>
    /// Updates a notification.
    /// </summary>
    /// <response code="200">OK - The notification was updated successfully.</response>
    /// <response code="400">BadRequest - The request data is invalid.</response>
    /// <remarks>
    /// Requires SuperAdmin or Admin role.
    /// </remarks>
    [HttpPut]
    [Authorize(Roles = nameof(Roles.SuperAdmin) + "," + nameof(Roles.Admin))]
    [ProducesResponseType(typeof(NotificationDto),StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateNotification([FromBody] NotificationDto notificationDto)
    {
        var updatedNotification = await _notificationService.UpdateNotificationAsync(notificationDto);
        return Ok(updatedNotification);
    }
}

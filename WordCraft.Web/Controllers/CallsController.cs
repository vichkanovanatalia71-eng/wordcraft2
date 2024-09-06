using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WordCraft.Extensions;
using WordCraft.Models;
using WordCraft.Models.Calls;
using WordCraft.Orders.Services;
using WordCraft.StreamIo.Services;

namespace WordCraft.Web.Controllers;

[ApiController]
[Route("[controller]/[action]")]
public class CallsController : ControllerBaseExtended
{
    private readonly IOrderService _orderService;
    private readonly ICallHistoryService _callHistoryService;
    
    public CallsController(IOrderService orderService, ICallHistoryService callHistoryService)
    {
        _orderService = orderService;
        _callHistoryService = callHistoryService;
    }

    /// <summary>
    /// Starts a new call.
    /// </summary>
    /// <param name="request">Contains details about the call.</param>
    /// <returns>No content (200) on success.</returns>
    /// <response code="200">OK - The call was started successfully.</response>
    /// <response code="400">BadRequest - Invalid request data (e.g., missing required fields).</response>
    /// <remarks>
    /// Requires any authenticated user role. GuestId and OrderId are not required.
    /// </remarks>
    [HttpPut]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorHandlerResponse) ,StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> StartCall([FromBody] StartCallRequest request)
    {
        await _callHistoryService.AddCallHistory(request);
        return Ok();
    }

    /// <summary>
    /// Updates the status of a call.
    /// </summary>
    /// <param name="request">Contains the call ID and the new status.</param>
    /// <returns>No content (200) on success.</returns>
    /// <response code="200">OK - The call status was updated successfully.</response>
    /// <response code="400">BadRequest - Invalid request data (e.g., call not found or invalid status).</response>
    /// <remarks>
    /// Requires any authenticated user role. 
    /// </remarks>
    [HttpPatch]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorHandlerResponse) ,StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateCallStatus([FromBody] UpdateCallStatusRequest request)
    {
        var userId = this.GetCurrentUserGuid();
        await _callHistoryService.UpdateCallStatus(userId, request);
        return Ok();
    }

    /*/// <summary>
    /// Marks an order as completed (archived) for the currently authenticated user.
    /// </summary>
    /// <param name="orderId">The unique identifier of the order to archive.</param>
    /// <returns>No content (200) on success.</returns>
    /// <response code="200">OK - The order was archived successfully.</response>
    /// <response code="400">BadRequest - The request data is invalid (e.g., order not found).</response>
    /// <remarks>
    /// Requires any authenticated user role.
    /// </remarks>
    [HttpPost]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorHandlerResponse) ,StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> EndCall([FromQuery] int orderId)
    {
        var userId = this.GetCurrentUserGuid();
        await _orderService.ArchiveOrderAsync(userId, orderId);
        return Ok();
    }*/
}

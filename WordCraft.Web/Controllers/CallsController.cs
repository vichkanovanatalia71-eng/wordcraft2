using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WordCraft.Extensions;
using WordCraft.Models;
using WordCraft.Orders.Services;

namespace WordCraft.Web.Controllers;

[ApiController]
[Route("[controller]/[action]")]
public class CallsController : ControllerBaseExtended
{
    private readonly IOrderService _orderService;
    
    public CallsController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpPut]
    [Authorize]
    public async Task<IActionResult> StartCall()
    {
        return Ok();
    }

    [HttpPatch]
    [Authorize]
    public async Task<IActionResult> UpdateCallStatus()
    {
        return Ok();
    }

    /// <summary>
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
    }
}

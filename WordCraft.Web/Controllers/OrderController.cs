using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WordCraft.Constants.Enums;
using WordCraft.Extensions;
using WordCraft.Extensions.Pagination;
using WordCraft.Models.Orders;
using WordCraft.Models.Orders.Dto;
using WordCraft.Orders.Services;

namespace WordCraft.Web.Controllers;

[ApiController]
[Route("[controller]/[action]")]
public class OrderController : ControllerBaseExtended
{
    private readonly IOrderService _orderService;
    
    public OrderController(IOrderService orderService)
    {
        _orderService = orderService;
    }
    
    /// <summary>
    /// Gets a paginated list of orders for the currently authenticated user based on their roles.
    /// </summary>
    /// <param name="request">The criteria for filtering and paging the order list.</param>
    /// <returns>A paginated list of order data.</returns>
    /// <response code="200">OK - The list of orders was retrieved successfully.</response>
    /// <remarks>
    /// Requires Translator or User role.
    /// - 'IsArchived' parameter allows filtering archived orders.
    /// - Default page size is 10 and page index is 1.
    /// </remarks>
    [HttpPost]
    [Authorize(Roles = nameof(Roles.Translator) + "," + nameof(Roles.User))]
    [ProducesResponseType(typeof(PaginatedList<OrderDto>),StatusCodes.Status200OK)]
    public async Task<IActionResult> GetOrderList([FromBody] GetOrderListRequest request)
    {
        var userId = this.GetCurrentUserGuid();
        var roles = this.GetCurrentUserRoles();
        var orderList = await _orderService.GetOrderListByUserIdAndRolesAsync(userId, roles, request);
        return Ok(orderList);
    }
    
    /// <summary>
    /// Creates a new order for the currently authenticated user.
    /// </summary>
    /// <param name="request">The details of the new order.</param>
    /// <returns>The newly created order data.</returns>
    /// <response code="200">OK - The order was created successfully.</response>
    /// <remarks>
    /// Requires Translator or User role.
    /// - 'OrderDate' specifies the date of the order.
    /// - 'Comment' allows adding an optional comment to the order.
    /// </remarks>
    [HttpPut]
    [Authorize(Roles = nameof(Roles.Translator) + "," + nameof(Roles.User))]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> AddOrder([FromBody] AddOrderRequest request)
    {
        var userId = this.GetCurrentUserGuid();
        var roles = this.GetCurrentUserRoles();
        var newOrder = await _orderService.AddOrderAsync(userId, roles, request);
        return Ok(newOrder);
    }
    
}
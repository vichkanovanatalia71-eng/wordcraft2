using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WordCraft.Companies.Services;
using WordCraft.Extensions;
using WordCraft.Extensions.Pagination;
using WordCraft.Models;
using WordCraft.Models.Calls;
using WordCraft.Models.Calls.Dto;
using WordCraft.Models.Pagination;
using WordCraft.Orders.Services;
using WordCraft.StreamIo.Services;
using WordCraft.Users.Services;

namespace WordCraft.Web.Controllers;

[ApiController]
[Route("[controller]/[action]")]
public class CallsController : ControllerBaseExtended
{
    private readonly IOrderService _orderService;
    private readonly ICallHistoryService _callHistoryService;
    private readonly ITranslatorService _translatorService;
    private readonly ICompanyService _companyService;
    
    public CallsController(IOrderService orderService, ICallHistoryService callHistoryService, ITranslatorService translatorService, ICompanyService companyService)
    {
        _orderService = orderService;
        _callHistoryService = callHistoryService;
        _translatorService = translatorService;
        _companyService = companyService;
    }
    
    /// <summary>
    /// Gets a paginated list of the authenticated user's call history.
    /// </summary>
    /// <param name="paginationListRequest">The pagination request.</param>
    /// <returns>A paginated list of user call history data.</returns>
    /// <response code="200">OK - The list of user call history was retrieved successfully.</response>
    /// <remarks>
    /// Requires any authenticated user role.
    /// </remarks>
    [HttpPost]
    [Authorize]
    [ProducesResponseType(typeof(PaginatedList<UserCallHistoryDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPersonalCalls([FromBody] PaginatedListRequest paginationListRequest)
    {
        var userId = this.GetCurrentUserGuid();
        var callList = await _callHistoryService.GetUserCallHistoryListAsync(userId, paginationListRequest);
        return Ok(callList);
    }
    
    /// <summary>
    /// Gets call participants for a QR code widget request.
    /// </summary>
    /// <param name="request">The widget request details.</param>
    /// <returns>The call participants (responsible person and translator).</returns>
    /// <response code="200">OK - The call participants were retrieved successfully.</response>
    /// <response code="400">BadRequest - An error occurred while retrieving the call participants.</response>
    /// <remarks>
    /// Requires any authenticated user role.
    /// </remarks>
    [HttpPost]
    [Authorize]
    [ProducesResponseType(typeof(CallParticipants), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorHandlerResponse) ,StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetCallParticipantsFromWidget([FromBody] GetCallParticipantsFromWidgetRequest request)
    {
        var responsiblePersonId = await _companyService.GetResponsiblePersonAsync(request);
        var translatorId = await _translatorService.GetAvailableTranslator();
        return Ok(new CallParticipants { ResponsiblePersonId = responsiblePersonId, TranslatorId = translatorId });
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

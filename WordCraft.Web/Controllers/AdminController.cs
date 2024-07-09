using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WordCraft.Constants.Enums;
using WordCraft.Extensions;
using WordCraft.Extensions.Pagination;
using WordCraft.Models;
using WordCraft.Models.Admin;
using WordCraft.Models.Pagination;
using WordCraft.Models.Users.Dto;
using WordCraft.Models.UsersWorkSchedule;
using WordCraft.Users.Services;

namespace WordCraft.Web.Controllers;

[ApiController]
[Route("[controller]/")]
public class AdminController : ControllerBaseExtended
{
    private const string ControllerScheduleNaming = "Schedule";
    private readonly IUserService _userService;
    private readonly IUserWorkScheduleService _userWorkScheduleService;
    
    public AdminController(IUserService userService, IUserWorkScheduleService userWorkScheduleService)
    {
        _userService = userService;
        _userWorkScheduleService = userWorkScheduleService;
    }

    /// <summary>
    /// Gets a paginated list of translators based on search criteria.
    /// </summary>
    /// <param name="request">The search criteria for filtering translators.</param>
    /// <returns>A paginated list of translator data.</returns>
    /// <response code="200">OK - The list of translators was retrieved successfully.</response>
    /// <remarks>
    /// Requires SuperAdmin or Admin role. Possible order directions: `DESC`, `ASC`
    /// </remarks>
    [HttpPost]
    [Route("[Action]")]
    [Authorize(Roles = nameof(Roles.SuperAdmin) + "," + nameof(Roles.Admin))]
    [ProducesResponseType(typeof(PaginatedList<TranslatorDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTranslatorsList([FromBody] PaginatedListSearchRequest request)
    {
        var translatorsList = await _userService.GetTranslatorsListAsync(request);
        return Ok(translatorsList);
    }

    /// <summary>
    /// Gets a paginated list of clients based on search criteria.
    /// </summary>
    /// <param name="request">The search criteria for filtering clients.</param>
    /// <returns>A paginated list of client data.</returns>
    /// <response code="200">OK - The list of clients was retrieved successfully.</response>
    /// <remarks>
    /// Requires SuperAdmin or Admin role. Possible order directions: `DESC`, `ASC`
    /// </remarks>
    [HttpPost]
    [Route("[Action]")]
    [Authorize(Roles = nameof(Roles.SuperAdmin) + "," + nameof(Roles.Admin))]
    [ProducesResponseType(typeof(PaginatedList<ClientDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetClientsList([FromBody] PaginatedListSearchRequest request)
    {
        var clientsList = await _userService.GetClientListAsync(request);
        return Ok(clientsList);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <remarks>
    /// Do not try it at home
    /// </remarks>
    [HttpPut]
    [Route("[Action]")]
    [Authorize(Roles = nameof(Roles.SuperAdmin))]
    public async Task<IActionResult> Insert1000Translators()
    {
        await _userService.Insert1000TranslatorsAsync();
        return Ok();
    }

    /// <summary>
    /// Gets the translator schedule for a specific translator.
    /// </summary>
    /// <param name="translatorId">The unique identifier of the translator.</param>
    /// <returns>A list of the translator's work schedules.</returns>
    /// <response code="200">OK - The translator schedule was retrieved successfully.</response>
    /// <remarks>
    /// Requires SuperAdmin or Admin role.
    /// </remarks>
    [HttpGet]
    [Route(ControllerScheduleNaming)]
    [ProducesResponseType(typeof(PaginatedList<TranslatorDto>), StatusCodes.Status200OK)]
    [Authorize(Roles = nameof(Roles.SuperAdmin) + "," + nameof(Roles.Admin))]
    public async Task<IActionResult> GetTranslatorSchedule([FromQuery] Guid translatorId)
    {
        var userWorkScheduleList = await _userWorkScheduleService.GetUserWorkScheduleByUserIdAsync(translatorId);
        return Ok(userWorkScheduleList);
    }

    /// <summary>
    /// Removes a translator schedule by its ID.
    /// </summary>
    /// <param name="scheduleId">The unique identifier of the schedule to remove.</param>
    /// <returns>No content (200) on success.</returns>
    /// <response code="200">OK - The translator schedule was removed successfully.</response>
    /// <response code="400">BadRequest - The schedule ID is invalid or not found.</response>
    /// <remarks>
    /// Requires SuperAdmin or Admin role.
    /// </remarks>
    [HttpDelete]
    [Route(ControllerScheduleNaming)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorHandlerResponse), StatusCodes.Status400BadRequest)]
    [Authorize(Roles = nameof(Roles.SuperAdmin) + "," + nameof(Roles.Admin))]
    public async Task<IActionResult> RemoveTranslatorSchedule([FromQuery] int scheduleId)
    {
        await _userWorkScheduleService.RemoveUserWorkScheduleByIdAsync(scheduleId);
        return Ok();
    }

    /// <summary>
    /// Adds a new translator schedule.
    /// </summary>
    /// <param name="request">The details of the new translator schedule.</param>
    /// <returns>The newly created translator schedule.</returns>
    /// <response code="200">OK - The translator schedule was added successfully.</response>
    /// <response code="400">BadRequest - The request data is invalid.</response>
    /// <remarks>
    /// Requires SuperAdmin or Admin role.
    /// </remarks>
    [HttpPut]
    [Route(ControllerScheduleNaming)]
    [ProducesResponseType(typeof(UserWorkScheduleDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorHandlerResponse), StatusCodes.Status400BadRequest)]
    [Authorize(Roles = nameof(Roles.SuperAdmin) + "," + nameof(Roles.Admin))]
    public async Task<IActionResult> AddTranslatorSchedule([FromBody] AddUserWorkScheduleRequest request)
    {
        var newSchedule = await _userWorkScheduleService.AddUserWorkScheduleAsync(request);
        return Ok(newSchedule);
    }
    
    /// <summary>
    /// Updates an existing translator schedule.
    /// </summary>
    /// <param name="request">The updated details of the translator schedule.</param>
    /// <returns>The updated translator schedule.</returns>
    /// <response code="200">OK - The translator schedule was updated successfully.</response>
    /// <response code="400">BadRequest - The request data is invalid.</response>
    /// <remarks>
    /// Requires SuperAdmin or Admin role.
    /// </remarks>
    [HttpPatch]
    [Route(ControllerScheduleNaming)]
    [ProducesResponseType(typeof(UserWorkScheduleDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorHandlerResponse), StatusCodes.Status400BadRequest)]
    [Authorize(Roles = nameof(Roles.SuperAdmin) + "," + nameof(Roles.Admin))]
    public async Task<IActionResult> UpdateTranslatorSchedule([FromBody] UserWorkScheduleDto request)
    {
        var newSchedule = await _userWorkScheduleService.UpdateUserWorkScheduleAsync(request);
        return Ok(newSchedule);
    }

    /// <summary>
    /// Adds a new translator to the system.
    /// </summary>
    /// <param name="request">The details of the new translator.</param>
    /// <returns>The newly created translator data.</returns>
    /// <response code="200">OK - The translator was added successfully.</response>
    /// <response code="400">BadRequest - The request data is invalid.</response>
    /// <remarks>
    /// Requires SuperAdmin or Admin role.
    /// </remarks>
    [HttpPut]
    [Route("[Action]")]
    [Authorize(Roles = nameof(Roles.SuperAdmin) + "," + nameof(Roles.Admin))]
    public async Task<IActionResult> AddTranslator([FromBody] AddTranslatorRequest request)
    {
        var newTranslator = await _userService.AddTranslatorAsync(request);
        return Ok(newTranslator);
    }
    
    /// <summary>
    /// Updates an existing translator's information.
    /// </summary>
    /// <param name="request">The updated details of the translator.</param>
    /// <returns>The updated translator data.</returns>
    /// <response code="200">OK - The translator was updated successfully.</response>
    /// <response code="400">BadRequest - The request data is invalid.</response>
    /// <remarks>
    /// Requires SuperAdmin or Admin role.
    /// </remarks>
    [HttpPatch]
    [Route("[Action]")]
    [Authorize(Roles = nameof(Roles.SuperAdmin) + "," + nameof(Roles.Admin))]
    public async Task<IActionResult> UpdateTranslator([FromBody] UpdateTranslatorRequest request)
    {
        var newTranslator = await _userService.UpdateTranslatorAsync(request);
        return Ok(newTranslator);
    }
    
    /// <summary>
    /// Disables a translator by ID.
    /// </summary>
    /// <param name="translatorId">The unique identifier of the translator to disable.</param>
    /// <returns>No content (200) on success.</returns>
    /// <response code="200">OK - The translator was disabled successfully.</response>
    /// <remarks>
    /// Requires SuperAdmin or Admin role.
    /// </remarks>
    [HttpDelete]
    [Route("[Action]")]
    [Authorize(Roles = nameof(Roles.SuperAdmin) + "," + nameof(Roles.Admin))]
    public async Task<IActionResult> RemoveTranslator([FromQuery] Guid translatorId)
    {
        await _userService.DisableTranslatorAsync(translatorId);
        return Ok();
    }
}
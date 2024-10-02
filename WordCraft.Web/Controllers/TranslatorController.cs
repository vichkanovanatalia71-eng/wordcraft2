using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WordCraft.Constants.Enums;
using WordCraft.Extensions;
using WordCraft.Models;
using WordCraft.Models.Users;
using WordCraft.Models.UsersWorkSchedule;
using WordCraft.Users.Services;

namespace WordCraft.Web.Controllers;

[ApiController]
[Route("[controller]/[action]")]
public class TranslatorController : ControllerBaseExtended
{
    private readonly ITranslatorService _translatorService;
    
    public TranslatorController(ITranslatorService translatorService)
    {
        _translatorService = translatorService;
    }

    /// <summary>
    /// Gets the current status of the authenticated translator.
    /// </summary>
    /// <param name="offset">Timezone offset.</param>
    /// <returns>The translator's current status.</returns>
    /// <response code="200">OK - The translator's current status was retrieved successfully.</response>
    /// <response code="400">BadRequest - An error occurred while retrieving the status.</response>
    /// <remarks>
    /// Requires Translator role.
    /// </remarks>
    [HttpGet]
    [Authorize(Roles = nameof(Roles.Translator))]
    [ProducesResponseType(typeof(TranslatorStatus),StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorHandlerResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetCurrentStatus([FromQuery] int offset = 3)
    {
        var userId = this.GetCurrentUserGuid();
        var status = await _translatorService.GetCurrentTranslatorHistoryAsync(userId, offset);
        return Ok(status);
    }

    /// <summary>
    /// Updates the current status of the authenticated translator.
    /// </summary>
    /// <param name="status">The new status to set.</param>
    /// <returns>No content (200) on success.</returns>
    /// <response code="200">OK - The translator's status was updated successfully.</response>
    /// <response code="400">BadRequest - An error occurred while updating the status.</response>
    /// <remarks>
    /// Requires Translator role.
    /// </remarks>
    [HttpPatch]
    [Authorize(Roles = nameof(Roles.Translator))]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorHandlerResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateCurrentStatus([FromBody] UpdateTranslatorStatusRequest status)
    {
        var userId = this.GetCurrentUserGuid();
        await _translatorService.UpdateTranslatorHistoryAsync(userId, status);
        return Ok();
    }
}
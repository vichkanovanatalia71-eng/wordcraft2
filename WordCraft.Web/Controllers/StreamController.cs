using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WordCraft.Extensions;
using WordCraft.Models.StreamIo;
using WordCraft.Models.Users;
using WordCraft.StreamIo;
using WordCraft.Users.Services;

namespace WordCraft.Web.Controllers;

[ApiController]
[Route("[controller]/[action]")]
public class StreamController : ControllerBaseExtended
{
    private readonly IStreamChatService _streamChatService;
    private readonly IDeviceTokenService _deviceTokenService;
    private readonly ITranslatorService _translatorService;
    
    public StreamController(IStreamChatService streamChatService, IDeviceTokenService deviceTokenService, ITranslatorService translatorService)
    {
        _streamChatService = streamChatService;
        _deviceTokenService = deviceTokenService;
        _translatorService = translatorService;
    }

    /// <summary>
    /// Gets a Stream io token for the currently authenticated user.
    /// </summary>
    /// <returns>A Stream io token.</returns>
    /// <response code="200">OK - The Stream io token was generated successfully.</response>
    /// <remarks>
    /// Requires any authenticated user role.
    /// </remarks>
    [HttpGet]
    [Authorize]
    [ProducesResponseType(typeof(StreamToken), StatusCodes.Status200OK)]
    public async Task<IActionResult> Token()
    {
        var userId = this.GetCurrentUserGuid();
        var token = await _streamChatService.CreateToken(userId.ToString());
        return Ok(new StreamToken { UserId = userId, Token = token });
    }

    /// <summary>
    /// Updates the device ID and FirebaseToken for the currently authenticated user.
    /// </summary>
    /// <param name="request">Contains the new device ID and token.</param>
    /// <returns>No content (200) on success.</returns>
    /// <response code="200">OK - Device ID updated successfully.</response>
    /// <remarks>
    /// Requires any authenticated user role.
    /// </remarks>
    [HttpPost]
    [Authorize]
    [ProducesResponseType( StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateDeviceIdAndToken([FromBody] UpdateDeviceIdRequest request)
    {
        var userId = this.GetCurrentUserGuid();
        await _deviceTokenService.UpdateDeviceIdAsync(userId, request.Token, request.DeviceId);
        return Ok();
    }

    /// <summary>
    /// Gets the ID of an available translator.
    /// </summary>
    /// <returns>The ID of the available translator for express calls.</returns>
    /// <response code="200">OK - The ID of the available translator was retrieved successfully.</response>
    /// <remarks>
    /// Requires any authenticated user role.
    /// </remarks>
    [HttpGet]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAvailableTranslator()
    {
        var translatorId = await _translatorService.GetAvailableTranslator();
        return Ok(new { translatorId = translatorId });
    }
}
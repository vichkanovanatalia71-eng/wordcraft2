using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WordCraft.Extensions;
using WordCraft.Models.StreamIo;
using WordCraft.StreamIo;

namespace WordCraft.Web.Controllers;

[ApiController]
[Route("[controller]/[action]")]
public class StreamController : ControllerBaseExtended
{
    private readonly IStreamChatService _streamChatService;
    
    public StreamController(IStreamChatService streamChatService)
    {
        _streamChatService = streamChatService;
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
}
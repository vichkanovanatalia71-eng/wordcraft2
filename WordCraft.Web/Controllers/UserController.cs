using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WordCraft.Extensions;
using WordCraft.Models.Users.Dto;
using WordCraft.Users.Services;

namespace WordCraft.Web.Controllers;

[ApiController]
[Route("[controller]/[action]")]
public class UserController : ControllerBaseExtended
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    /// <summary>
    /// Gets information about the currently authenticated user.
    /// </summary>
    /// <returns>The data of the currently authenticated user.</returns>
    /// <response code="200">OK - The user data was retrieved successfully.</response>
    /// <response code="401">Unauthorized - The user is not authenticated.</response>
    /// <remarks>
    /// Requires any authenticated user role.
    /// </remarks>
    [HttpGet]
    [Authorize]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> Me()
    {
        var userGuid = GetCurrentUserGuid();
        var userData = await _userService.GetUserByGuidAsync(userGuid);
        return Ok(userData);
    }
}
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WordCraft.Auth.Services;
using WordCraft.Extensions;
using WordCraft.Models.Auth;
using WordCraft.Models.Users;
using WordCraft.Models.Users.Dto;
using WordCraft.Users.Services;

namespace WordCraft.Web.Controllers;

[ApiController]
[Route("[controller]/[action]")]
public class UserController : ControllerBaseExtended
{
    private readonly IUserService _userService;
    private readonly IAuthService _authService;

    public UserController(IUserService userService, IAuthService authService)
    {
        _userService = userService;
        _authService = authService;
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

    /// <summary>
    /// Updates the profile information for the currently authenticated user.
    /// </summary>
    /// <param name="request">The details for updating the user data.</param>
    /// <returns>The updated user data.</returns>
    /// <response code="200">OK - The user data was updated successfully.</response>
    /// <remarks>
    /// Requires any authenticated user role.
    /// </remarks>
    [HttpPatch]
    [Authorize]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateUserData([FromBody] UpdateUserDataRequest request)
    {
        var userGuid = GetCurrentUserGuid();
        var userData = await _authService.UpdateUserDataAsync(userGuid, request);
        return Ok(userData);
    }

    /// <summary>
    /// Updates the password for the currently authenticated user.
    /// </summary>
    /// <param name="request">The details for updating the password.</param>
    /// <returns>No content (200) on success.</returns>
    /// <response code="200">OK - The password was updated successfully.</response>
    /// <remarks>
    /// Requires any authenticated user role.
    /// </remarks>
    [HttpPatch]
    [Authorize]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdatePassword([FromBody] UpdatePasswordRequest request)
    {
        var currentUserId = this.GetCurrentUserGuid();
        await _authService.UpdatePasswordAsync(currentUserId, request);
        return Ok();
    }

    /// <summary>
    /// Updates the email address for the currently authenticated user.
    /// </summary>
    /// <param name="request">The details for updating the email address.</param>
    /// <returns>No content (200) on success.</returns>
    /// <response code="200">OK - The email update process has been initiated.</response>
    /// <remarks>
    /// Requires any authenticated user role.
    /// </remarks>
    [HttpPatch]
    [Authorize]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateEmail([FromBody] ConfirmEmailRequest request)
    {
        var currentUserId = this.GetCurrentUserGuid();
        await _authService.UpdateEmailAsync(currentUserId, request);
        return Ok();
    }

    /// <summary>
    /// Initiates the process to update the email address for the currently authenticated user.
    /// This sends a verification code to the new email address.
    /// </summary>
    /// <param name="request">The new email address.</param>
    /// <returns>No content (200) on success.</returns>
    /// <response code="200">OK - The verification code has been sent to the new email address.</response>
    /// <remarks>
    /// Requires any authenticated user role.
    /// </remarks>
    [HttpPost]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> SendOtpForEmailUpdate([FromBody] ResendConfirmEmailRequest request)
    {
        var currentUserId = this.GetCurrentUserGuid();
        await _authService.RequestEmailChangeAsync(currentUserId, request.Email);
        return Ok();
    }

    /// <summary>
    /// Resends the verification code for updating the email address for the currently authenticated user.
    /// </summary>
    /// <param name="request">The new email address.</param>
    /// <returns>No content (200) on success.</returns>
    /// <response code="200">OK - The verification code has been resent to the new email address.</response>
    /// <remarks>
    /// Requires any authenticated user role.
    /// </remarks>
    [HttpPost]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ResendOtpForEmailUpdate([FromBody] ResendConfirmEmailRequest request)
    {
        var currentUserId = this.GetCurrentUserGuid();
        await _authService.ResendRequestEmailChangeAsync(currentUserId, request.Email);
        return Ok();
    }
}
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WordCraft.Auth.Services;
using WordCraft.Extensions;
using WordCraft.Models;
using WordCraft.Models.Auth;
using WordCraft.Models.Users;
using WordCraft.Users.Services;

namespace WordCraft.Web.Controllers;

[ApiController]
[Route("[controller]/[action]")]
public class AuthController : ControllerBaseExtended
{
    private readonly IAuthService _authService;
    private readonly IDeviceTokenService _deviceTokenService;
    
    public AuthController(IAuthService authService, IDeviceTokenService deviceTokenService)
    {
        _authService = authService;
        _deviceTokenService = deviceTokenService;
    }

    /// <summary>
    /// Authenticates the user and generates an authentication bearer token based on the provided credentials.
    /// </summary>
    /// <param name="request">The email address and password of the user trying to sign in. <see cref="SignInRequest"/></param>
    /// <returns>
    /// Returns a 200 OK status if the sign-in is successful. 
    /// Returns a 400 Bad Request status along with an error response if there's a problem.
    /// </returns>
    /// <remarks>
    /// Upon successful validation of the user's credentials, endpoint returns bearer token.
    /// </remarks>
    /// <response code="200">Returns if the user sign-in using email and password is successful.</response>
    /// <response code="400">Returns an error response if there's a problem with the sign-in process.</response>
    [HttpPost]
    [ProducesResponseType(typeof(SignInResponse),StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorHandlerResponse) ,StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> SignIn([FromBody] SignInRequest request)
    {
        return Ok(await _authService.SignIn(request));
    }
    
    /// <summary>
    /// Endpoint to handle user sign-up requests.
    /// </summary>
    /// <param name="signUpUserRequest">The request containing the details for the user sign-up.</param>
    /// <returns>
    /// Returns a 200 OK status if the sign-up is successful. 
    /// Returns a 400 Bad Request status along with an error response if there's a problem.
    /// </returns>
    /// <response code="200">Returns if the user sign-up is successful.</response>
    /// <response code="400">Returns an error response if there's a problem with the sign-up process.</response>
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorHandlerResponse) ,StatusCodes.Status400BadRequest)]
    [HttpPost]
    public async Task<IActionResult> SignUp([FromBody] SignUpUserRequest signUpUserRequest)
    {
        var createdUser = await _authService.SignUpUserAsync(signUpUserRequest);
        
        return Ok();
    }

    /// <summary>
    /// Confirms the user's email address.
    /// </summary>
    /// <param name="confirmEmailRequest">The request containing the email confirmation details.</param>
    /// <returns>An <see cref="IActionResult"/> indicating the result of the operation.</returns>
    /// <response code="200">If the email confirmation is successful.</response>
    /// <response code="400">If the email confirmation request is invalid.</response>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorHandlerResponse) ,StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ConfirmEmail([FromBody] ConfirmEmailRequest confirmEmailRequest)
    {
        await _authService.ConfirmEmailAsync(confirmEmailRequest);
        return Ok();
    }

    /// <summary>
    /// Resends the email confirmation.
    /// </summary>
    /// <param name="request">The request containing the details needed to resend the email confirmation.</param>
    /// <returns>An <see cref="IActionResult"/> indicating the result of the operation.</returns>
    /// <response code="200">If the email confirmation resend is successful.</response>
    /// <response code="400">If the email confirmation resend request is invalid.</response>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorHandlerResponse) ,StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ResendEmailConfirmation([FromBody] ResendConfirmEmailRequest request)
    {
        await _authService.ResendEmailConfirmationAsync(request);
        return Ok();
    }
    
    /// <summary>
    /// Endpoint for refreshing a JWT access token.
    /// </summary>
    /// <remarks>
    /// This endpoint accepts a `RefreshTokenModel` object in the request body.
    /// - If the refresh token is valid, a new access token will be generated and returned in the response.
    /// - If the refresh token is invalid or there's an error processing the request, a `BadRequest` response with an `ErrorHandlerResponse` object will be returned.
    /// </remarks>
    /// <param name="model">The `RefreshTokenModel` containing the refresh token.</param>
    /// <returns>An `OkObjectResult` containing the new access token on success, or a `BadRequestObjectResult` containing an error message on failure.</returns>
    /// <response code="200">Returns the new access and refresh token.</response>
    /// <response code="400">Returns an `ErrorHandlerResponse` if the refresh token is invalid or there's an error processing the request.</response>
    [HttpPost]
    [ProducesResponseType(typeof(RefreshTokenModel), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorHandlerResponse) ,StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Refresh(RefreshTokenModel model)
    {
        return Ok(await _authService.RefreshToken(model));
    }

    /// <summary>
    /// Resends a password reset request to the user's email address.
    /// </summary>
    /// <param name="request">The object containing the user's email address.</param>
    /// <returns>An IActionResult object with a 200 OK status code if successful, 
    /// or a 400 Bad Request status code with an ErrorHandlerResponse object containing 
    /// error details if the request fails.</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorHandlerResponse) ,StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ResendPasswordResetRequest([FromBody] ResendPasswordResetRequest request)
    {
        await _authService.ResendPasswordResetAsync(request);
        return Ok();
    }
    
    /// <summary>
    /// Initiates a password reset request for the provided email address.
    /// </summary>
    /// <param name="request">The user's email address.</param>
    /// <returns>An IActionResult object with a 200 OK status code if successful, 
    /// or a 400 Bad Request status code with an ErrorHandlerResponse object containing 
    /// error details if the request fails.</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorHandlerResponse) ,StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> PasswordResetRequest([FromBody] PasswordResetRequest request)
    {
        await _authService.RequestResetPasswordAsync(request.Email);
        return Ok();
    }
    
    /// <summary>
    /// Resets the user's password using the provided password reset request information.
    /// </summary>
    /// <param name="request">The object containing the password reset token and new password.</param>
    /// <returns>An IActionResult object with a 200 OK status code if successful, 
    /// or a 400 Bad Request status code with an ErrorHandlerResponse object containing 
    /// error details if the request fails.</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorHandlerResponse) ,StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
    {
        await _authService.ChangePasswordAsync(request);
        return Ok();
    }
    
    /// <summary>
    /// Validates a One-Time Password (OTP) provided by the user.
    /// </summary>
    /// <param name="request">The object containing the user's information and the OTP.</param>
    /// <returns>An IActionResult object with a 200 OK status code if the OTP is valid, 
    /// or a 400 Bad Request status code with an ErrorHandlerResponse object containing 
    /// error details if the OTP is invalid.</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorHandlerResponse) ,StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CheckOtp([FromBody] CheckOtpRequest request)
    {
        await _authService.CheckOtpAsync(request);
        return Ok();
    }
    
    /// <summary>
    /// Logs out the currently authenticated user.
    /// </summary>
    /// <remarks>
    /// This endpoint requires authorization (user must be signed in). 
    /// </remarks>
    /// <returns>
    /// On success:
    ///   - Status code: 200 OK
    ///   - No response body (empty).
    /// </returns>
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> LogOut([FromBody] ClearDeviceIdRequest request)
    {
        //var email = this.GetUserEmailOrDefaultFromHttpContext();
        //await _authService.RevokeRefreshTokenAsync(email ?? string.Empty);
        var userId = this.GetCurrentUserGuid();
        await _deviceTokenService.RemoveDeviceTokenAsync(userId, request.DeviceId);
        return Ok();
    }
}
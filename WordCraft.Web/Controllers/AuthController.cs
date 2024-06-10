using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using WordCraft.Auth.Services;
using WordCraft.Models.Auth;

namespace WordCraft.Web.Controllers;

[ApiController]
[Route("[controller]/[action]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    
    public AuthController(IAuthService authService)
    {
        _authService = authService;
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
    public async Task<IActionResult> SignIn(SignInRequest request)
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
    [HttpPost]
    public async Task<IActionResult> SignUp(SignUpUserRequest signUpUserRequest)
    {
        var createdUser = await _authService.SignUpUserAsync(signUpUserRequest);
        
        return Created();
    }
    
    /*[HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Refresh(RefreshTokenModel model)
    {
        var dd = await _authService.RefreshToken(model);
        return Ok("DA?");
    }

    [HttpPost]
    public async Task<IActionResult> ConfirmEmail(string token)
    {
        return Ok();
    }

    [HttpPost]
    public async Task<IActionResult> ResendEmailConfirmation([FromBody] ResendConfirmationEmailRequest request)
    {
        return Ok();
    }

    [HttpPost]
    public async Task<IActionResult> RequestResetPassword([FromBody] ResetPasswordRequest request)
    {
        return Ok();
    }

    [HttpPost]
    public async Task<IActionResult> ResetPassword(string email)
    {
        return Ok();
    }

    [HttpPost]
    public async Task<IActionResult> LogOut()
    {
        return Ok();
    }*/
}
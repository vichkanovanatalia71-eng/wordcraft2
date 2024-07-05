using WordCraft.Data.Models.Users;
using WordCraft.Exceptions.Exceptions;
using WordCraft.Models.Auth;
using WordCraft.Models.Users;
using WordCraft.Models.Users.Dto;

namespace WordCraft.Auth.Services;

public interface IAuthService
{
    /// <summary>
    /// Signs a user in and returns a SignInResponse containing the JWT token and refresh token.
    /// </summary>
    /// <param name="request">The SignInRequest object containing the user's email and password.</param>
    /// <returns>A SignInResponse object containing the JWT token and refresh token.</returns>
    /// <exception cref="BadRequestException">Thrown if the email or password is invalid.</exception>
    Task<SignInResponse> SignIn(SignInRequest request);
    
    /// <summary>
    /// Refreshes a JWT token using a valid refresh token.
    /// </summary>
    /// <param name="model">The RefreshTokenModel object containing the JWT token and refresh token.</param>
    /// <returns>A SignInResponse object containing a new JWT token and refresh token.</returns>
    /// <exception cref="BadRequestException">Thrown if the JWT token is invalid, the refresh token is wrong or expired, or the user cannot be found.</exception>
    Task<RefreshTokenModel> RefreshToken(RefreshTokenModel model);
    
    /// <summary>
    /// Signs up a new user and sends an OTP code to their email for verification.
    /// </summary>
    /// <param name="signUpUserRequest">The SignUpUserRequest object containing the user's information.</param>
    /// <returns>A User object representing the newly created user.</returns>
    /// <exception cref="BadRequestException">Thrown if a user with the provided email already exists.</exception>
    Task<User> SignUpUserAsync(SignUpUserRequest signUpUserRequest);
    
    /// <summary>
    /// Confirms a user's email address after verifying the provided OTP code.
    /// </summary>
    /// <param name="confirmEmailRequest">The ConfirmEmailRequest object containing the user's email and OTP code.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    /// <exception cref="BadRequestException">Thrown if the provided OTP code is wrong or expired, or the email is already confirmed.</exception>
    Task ConfirmEmailAsync(ConfirmEmailRequest confirmEmailRequest);
    
    /// <summary>
    /// Resends an email confirmation OTP code to a user if their email is not yet confirmed.
    /// </summary>
    /// <param name="request">The ResendConfirmEmailRequest object containing the user's email.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    /// <exception cref="BadRequestException">Thrown if the user does not exist or their email is already confirmed.</exception>
    Task ResendEmailConfirmationAsync(ResendConfirmEmailRequest request);
    
    /// <summary>
    /// Requests a password reset for a user and sends an OTP code to their email.
    /// </summary>
    /// <param name="email">The email address of the user requesting a password reset.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task RequestResetPasswordAsync(string email);
    
    /// <summary>
    /// Resends a password reset OTP code to a user if they have requested a password reset.
    /// </summary>
    /// <param name="request">The ResendPasswordResetRequest object containing the user's email.</param>
    /// <exception cref="BadRequestException">Thrown if the user does not exist.</exception>
    Task ResendPasswordResetAsync(ResendPasswordResetRequest request);
    
    /// <summary>
    /// Changes a user's password after verifying the provided OTP code.
    /// </summary>
    /// <param name="request">The ResetPasswordRequest object containing the user's email, OTP code, and new password.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    /// <exception cref="BadRequestException">Thrown if the provided OTP code is wrong or expired.</exception>
    Task ChangePasswordAsync(ResetPasswordRequest request);
    
    /// <summary>
    /// Verifies the provided OTP code for a user.
    /// </summary>
    /// <param name="request">The CheckOtpRequest object containing the user's email and OTP code.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    /// <exception cref="BadRequestException">Thrown if the provided OTP code is wrong or expired.</exception>
    Task CheckOtpAsync(CheckOtpRequest request);
    
    /// <summary>
    /// Revokes a user's refresh token by setting its expiry date to the past.
    /// </summary>
    /// <param name="email">The email address of the user.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task RevokeRefreshTokenAsync(string email);

    Task RequestEmailChangeAsync(Guid userId, string email);
    Task ResendRequestEmailChangeAsync(Guid userId, string email);
    Task UpdateEmailAsync(Guid userId, ConfirmEmailRequest confirmEmailRequest);
    Task UpdatePasswordAsync(Guid userId, UpdatePasswordRequest passwordRequest);
    Task<UserDto> UpdateUserDataAsync(Guid userId, UpdateUserDataRequest request);
}

using WordCraft.Data.Models.Users;
using WordCraft.Models.Auth;

namespace WordCraft.Auth.Services;

public interface IAuthService
{
    Task<SignInResponse> SignIn(SignInRequest request);
    Task<SignInResponse> RefreshToken(RefreshTokenModel model);
    Task<User> SignUpUserAsync(SignUpUserRequest signUpUserRequest);
    Task ConfirmEmailAsync(ConfirmEmailRequest confirmEmailRequest);
    Task ResendEmailConfirmationAsync(ResendConfirmEmailRequest request);
    Task RequestResetPasswordAsync(string email);
    Task ResendPasswordResetAsync(ResendPasswordResetRequest request);
    Task ChangePasswordAsync(ResetPasswordRequest request);
    Task CheckOtpAsync(CheckOtpRequest request);
    Task RevokeRefreshTokenAsync(string accessToken);
}

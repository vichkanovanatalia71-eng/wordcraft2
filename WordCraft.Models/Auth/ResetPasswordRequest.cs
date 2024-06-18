namespace WordCraft.Models.Auth;

public class ResetPasswordRequest
{
    public string Email { get; set; }
    public string Password { get; set; }
    public string Otp { get; set; }
}

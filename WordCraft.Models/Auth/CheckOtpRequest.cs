namespace WordCraft.Models.Auth;

public class CheckOtpRequest
{
    public string Email { get; set; }
    public string Otp { get; set; }
}

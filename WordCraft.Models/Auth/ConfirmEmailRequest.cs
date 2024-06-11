namespace WordCraft.Models.Auth;

public class ConfirmEmailRequest
{
    public string Email { get; set; }
    public string Otp { get; set; }
}

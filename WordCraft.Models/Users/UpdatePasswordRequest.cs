namespace WordCraft.Models.Users;

public class UpdatePasswordRequest
{
    public string NewPassword { get; set; }
    public string OldPassword { get; set; }
}
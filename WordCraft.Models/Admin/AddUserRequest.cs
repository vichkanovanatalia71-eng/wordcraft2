namespace WordCraft.Models.Admin;

public class AddUserRequest
{
    public string UserName { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public string? AvatarUrl { get; set; }
}
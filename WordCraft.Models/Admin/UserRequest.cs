namespace WordCraft.Models.Admin;

public class UserRequest
{
    public string UserName { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public string? AvatarUrl { get; set; }
}

public class UpdateUserRequest : UserRequest
{
    public Guid Id { get; set; }
}
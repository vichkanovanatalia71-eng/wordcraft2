namespace WordCraft.Models.Admin;

public class AdminRequest
{
    public string UserName { get; set; }
    public string Email { get; set; }
    public string? AvatarUrl { get; set; }
}

public class UpdateAdminRequest : AdminRequest
{
    public Guid Id { get; set; }
}
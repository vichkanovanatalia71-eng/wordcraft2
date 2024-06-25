namespace WordCraft.Models.Users.Dto;

public class TranslatorDto : UserDto
{
    public Guid Id { get; set; }
    public string UserName { get; set; }
    public string Email { get; set; }
    public string AvatarUrl { get; set; }
    public string Phone { get; set; }
}

namespace WordCraft.Models.Users.Dto;

public class ClientDto : UserDto
{
    public Guid Id { get; set; }
    public string Plan { get; set; }
    public byte? PlanId { get; set; }
}
namespace WordCraft.Models.Users.Dto;

public class WorkerDto : UserDto
{
    public Guid Id { get; set; }
    public bool IsResponsible { get; set; }
}
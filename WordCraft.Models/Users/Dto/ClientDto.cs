namespace WordCraft.Models.Users.Dto;

public class ClientDto : UserDto
{
    public Guid Id { get; set; }
    public string Plan { get; set; }
    public byte? PlanId { get; set; }
    public string? ContractNumber { get; set; }
    public DateTime? ContractStartAt { get; set; }
    public DateTime? ContractFinishAt { get; set; }
}
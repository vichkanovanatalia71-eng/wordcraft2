namespace WordCraft.Models.UserPlans;

public class UpdatePlanRequest
{
    public Guid ClientId { get; set; }
    public byte? PlanId { get; set; }
    public string ContractNumber { get; set; }
    public DateTime? ContractStartAt { get; set; }
    public DateTime? ContractFinishAt { get; set; }
}
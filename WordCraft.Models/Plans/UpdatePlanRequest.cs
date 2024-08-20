namespace WordCraft.Models.Plans;

public class UpdatePlanRequest
{
    public Guid ClientId { get; set; }
    public byte? PlanId { get; set; }
}
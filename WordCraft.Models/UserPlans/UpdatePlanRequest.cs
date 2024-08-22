namespace WordCraft.Models.UserPlans;

public class UpdatePlanRequest
{
    public Guid ClientId { get; set; }
    public byte? PlanId { get; set; }
}
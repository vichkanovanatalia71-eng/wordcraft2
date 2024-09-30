namespace WordCraft.Data.Models.Plans;

public class UserPlanModel
{
    public Guid? UserId { get; set; }
    public Guid RequestId { get; set; }
    public string? AvatarUrl { get; set; }
    public string UserName { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public string Name { get; set; }
    public string Edrpou { get; set; }
    public string DirectorPosition { get; set; }
    public string IBAN { get; set; }
    public byte? OldPlanId { get; set; }
    public byte? NewPlanId { get; set; }
    public string? OldPlan { get; set; }
    public string? NewPlan { get; set; }
    public DateTime CreatedAt { get; set; }
}
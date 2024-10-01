namespace WordCraft.Models.Users.Dto;

public class UserPlanDto
{
    public string UserName { get; set; }
    public string AvatarUrl { get; set; }
    public Guid Id { get; set; }
    public string Plan { get; set; }
    public byte? PlanId { get; set; }
    public bool IsCompany { get; set; }
    public string CompanyName { get; set; }
}
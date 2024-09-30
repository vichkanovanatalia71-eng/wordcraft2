namespace WordCraft.Data.Models.Plans;

public class PlanRequest
{
    public Guid Id { get; set; }
    public string UserName { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public string Name { get; set; }
    public string Edrpou { get; set; }
    public string DirectorPosition { get; set; }
    public string IBAN { get; set; }
    public byte PlanId { get; set; }
    public DateTime CreatedAt { get; set; }
}
namespace WordCraft.Models.UserPlans;

public class OrderPlanRequest
{
    // as Посада керівника
    public string UserName { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    // as Ваше Ім'я 
    public string Name { get; set; }
    public string Edrpou { get; set; }
    public string DirectorPosition { get; set; }
    public string IBAN { get; set; }
    public byte PlanId { get; set; }
}
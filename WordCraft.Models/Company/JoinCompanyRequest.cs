namespace WordCraft.Models.Company;

public class JoinCompanyRequest
{
    public int CompanyId { get; set; }
    public Guid InviteToken { get; set; }
}
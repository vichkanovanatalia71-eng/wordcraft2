namespace WordCraft.Models.Company;

public class SetResponsibleRequest
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; } // owner
    public bool IsResponsible { get; set; }
}
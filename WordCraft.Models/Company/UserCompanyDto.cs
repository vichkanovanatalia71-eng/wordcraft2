namespace WordCraft.Models.Company;

public class UserCompanyDto
{
    public string Name { get; set; }
    public string Edrpou { get; set; }
    public string DirectorUserName { get; set; }
    public string DirectorPosition { get; set; }
    public string IBAN { get; set; }
    public string Website { get; set; }
    public string ContractNumber { get; set; }
    public DateTime? ContractStartAt { get; set; }
    public DateTime? ContractFinishAt { get; set; }
}
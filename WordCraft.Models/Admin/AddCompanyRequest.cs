using WordCraft.Models.Company;

namespace WordCraft.Models.Admin;

public class AddCompanyRequest
{
    public UserRequest UserData { get; set; }
    public List<CompanyWorkTimeDto> WorkTime { get; set; }
    public List<int>? TagIds { get; set; }
    public string Name { get; set; }
    public string Edrpou { get; set; }
    public string DirectorPosition { get; set; }
    public string IBAN { get; set; }
    public string Website { get; set; }
    public string? ContractNumber { get; set; } = "";
}
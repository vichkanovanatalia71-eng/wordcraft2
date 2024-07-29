using WordCraft.Models.Company;

namespace WordCraft.Models.Users.Dto;

public class CompanyDto : UserDto
{
    public List<CompanyWorkTimeDto> WorkTime { get; set; }
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Edrpou { get; set; }
    public string DirectorUserName { get; set; }
    public string DirectorPosition { get; set; }
    public string IBAN { get; set; }
    public string Website { get; set; }
}
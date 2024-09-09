using WordCraft.Models.Company;
using WordCraft.Models.Tags;

namespace WordCraft.Models.Users.Dto;

public class CompanyDto : UserDto
{
    public List<CompanyWorkTimeDto> WorkTime { get; set; }
    public Guid Id { get; set; }
    public List<TagDto> Tags { get; set; }
    public string Name { get; set; }
    public string Edrpou { get; set; }
    public string DirectorUserName { get; set; }
    public string DirectorPosition { get; set; }
    public string IBAN { get; set; }
    public string Website { get; set; }
    public string Plan { get; set; }
    public byte? PlanId { get; set; }
    public string ContractNumber { get; set; }
    public DateTime? ContractStartAt { get; set; }
    public DateTime? ContractFinishAt { get; set; }
}
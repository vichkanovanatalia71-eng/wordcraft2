using Microsoft.EntityFrameworkCore;
using WordCraft.Data.Access.Repositories.Companies;
using WordCraft.Data.Access.Repositories.Users;
using WordCraft.Data.Models.Companies;
using WordCraft.Exceptions.Exceptions;

namespace WordCraft.Companies.Services;

public class CompanyService : ICompanyService
{
    private readonly ICompanyRepository _companyRepository;
    private readonly ICompanyUserRepository _companyUserRepository;
    private readonly IUserRepository _userRepository;
    
    public CompanyService(ICompanyRepository companyRepository, IUserRepository userRepository, ICompanyUserRepository companyUserRepository)
    {
        _companyRepository = companyRepository;
        _userRepository = userRepository;
        _companyUserRepository = companyUserRepository;
    }

    public async Task AddUserToCompanyAsync(Guid userId, int companyId, Guid inviteKey)
    {
        var user = await _userRepository.GetUserByGuidAsync(userId);
        if (user == null)
        {
            throw new BadRequestException("Wrong user");
        }

        var company = await _companyRepository.GetCompanyByIdAsync(companyId);
        if (company == null)
        {
            throw new BadRequestException("Wrong company id");
        }

        if (company.InviteToken != inviteKey)
        {
            throw new BadRequestException("Wrong invite key");
        }

        var userCompany = await _companyUserRepository
            .GetCompanyUserAsync()
            .Where(s => s.UserId == userId && s.CompanyId == companyId)
            .FirstOrDefaultAsync();

        if (userCompany != null)
        {
            throw new BadRequestException("User already assigned to this company");
        }

        var newUserCompany = new CompanyUser()
        {
            CompanyId = companyId,
            UserId = userId
        };

        await _companyUserRepository.AddCompanyUserAsync(newUserCompany);
    }

    public async Task RemoveWorkerFromCompanyAsync(Guid workerId, Guid companyId)
    {
        var userCompany = await _companyUserRepository
            .GetCompanyUserAsync()
            .Where(s => s.UserId == workerId && s.Company.Owner.Id == companyId)
            .FirstOrDefaultAsync();

        if (userCompany != null)
        {
            await _companyUserRepository.DeleteCompanyUserAsync(userCompany);
        }
        else
        {
            throw new BadRequestException("Wrong data to remove");
        }
    }
}
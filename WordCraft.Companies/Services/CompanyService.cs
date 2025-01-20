using Microsoft.EntityFrameworkCore;
using WordCraft.Data.Access.Repositories.Companies;
using WordCraft.Data.Access.Repositories.Users;
using WordCraft.Data.Models.Companies;
using WordCraft.Exceptions.Exceptions;
using WordCraft.Extensions.QrCodeGenerator;
using WordCraft.Models.Calls;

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
            throw new BadRequestException("Не вірний користувач");
        }

        var company = await _companyRepository.GetCompanyByIdAsync(companyId);
        if (company == null)
        {
            throw new BadRequestException("Не вірний companyId");
        }

        if (company.InviteToken != inviteKey)
        {
            throw new BadRequestException("Не вірний ключ запрошення");
        }

        var userCompany = await _companyUserRepository
            .GetCompanyUserAsync()
            .Where(s => s.UserId == userId && s.CompanyId == companyId)
            .FirstOrDefaultAsync();

        if (userCompany != null)
        {
            throw new BadRequestException("Користувач уже прикріплений до цієї компанії");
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
            throw new BadRequestException("Не вірні дані для видалення");
        }
    }

    public async Task<Guid?> GetResponsiblePersonAsync(GetCallParticipantsFromWidgetRequest request)
    {
        var company = await _companyRepository.GetCompanyByIdAsync(request.CompanyId);
        if (company == null)
        {
            throw new BadRequestException("Не вірний companyId", "9017");
        }

        if (company.CallToken != request.CallToken)
        {
            throw new BadRequestException("Не вірний ключ дзвінка", "9016");
        }
        
        var companyUsers = await _companyUserRepository.GetCompanyUserAsync()
            .Where(s => s.CompanyId == request.CompanyId && s.IsResponsible == true && s.User.Disabled == false)
            .FirstOrDefaultAsync();

        return companyUsers?.UserId;
    }

    public async Task<byte[]> GetQrCodeForCompanyAsync(int companyId)
    {
        var company = await _companyRepository.GetCompanyByIdAsync(companyId);
        if (company == null)
        {
            throw new BadRequestException("Не вірний companyId", "9019");
        }
        var text = $"{QrCodeGenerator.QrPrefix}CompanyId={companyId}&CallToken={company.CallToken}";
        var qrCodeBytes = QrCodeGenerator.GenerateQrCode(text);
        return qrCodeBytes;
    }
}
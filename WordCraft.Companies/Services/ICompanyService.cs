using WordCraft.Models.Calls;

namespace WordCraft.Companies.Services;

public interface ICompanyService
{
    Task AddUserToCompanyAsync(Guid userId, int companyId, Guid inviteKey);
    Task RemoveWorkerFromCompanyAsync(Guid workerId, Guid companyId);
    Task<Guid?> GetResponsiblePersonAsync(GetCallParticipantsFromWidgetRequest request);
    Task<byte[]> GetQrCodeForCompanyAsync(int companyId);
}
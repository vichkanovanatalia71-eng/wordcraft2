using WordCraft.Models.Users;
using WordCraft.Models.UsersWorkSchedule;

namespace WordCraft.Users.Services;

public interface ITranslatorService
{
    Task<TranslatorStatus> GetCurrentTranslatorHistoryAsync(Guid userId);
    Task UpdateTranslatorHistoryAsync(Guid userId, UpdateTranslatorStatusRequest status);
    Task<Guid?> GetAvailableTranslator();
}
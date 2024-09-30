using WordCraft.Data.Models.Users;

namespace WordCraft.Data.Access.Repositories.Users;

public interface ITranslatorHistoryRepository
{
    IQueryable<TranslatorHistory> GetAllTranslatorHistory();

    Task AddTranslatorHistoryAsync(TranslatorHistory translatorHistory);

    Task<List<Guid>> GetCurrentlyWorkingUsersAsync();
}
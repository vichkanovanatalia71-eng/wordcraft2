using WordCraft.Data.Models.Calls;

namespace WordCraft.Data.Access.Repositories.Calls;

public interface ICallsRepository
{
    IQueryable<CallHistory> GetAllCallHistories();

    Task AddCallHistoryAsync(CallHistory callHistory);

    Task UpdateCallHistoryAsync(CallHistory callHistory);
}
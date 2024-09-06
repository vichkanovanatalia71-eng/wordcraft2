using WordCraft.Models.Calls;

namespace WordCraft.StreamIo.Services;

public interface ICallHistoryService
{
    Task AddCallHistory(StartCallRequest request);

    Task UpdateCallStatus(Guid userId, UpdateCallStatusRequest request);
}
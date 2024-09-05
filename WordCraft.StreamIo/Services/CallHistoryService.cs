using WordCraft.Data.Access.Repositories.Calls;
using WordCraft.Data.Models.Calls;

namespace WordCraft.StreamIo.Services;

public class CallHistoryService : ICallHistoryService
{
    private readonly ICallsRepository _callsRepository;
    
    public CallHistoryService(ICallsRepository callsRepository)
    {
        _callsRepository = callsRepository;
    }

    public async Task AddCallHistory()
    {
        var callHistory = new CallHistory()
        {

        };
        
        await _callsRepository.AddCallHistoryAsync(callHistory);
    }

    public async Task UpdateCallStatus()
    {
        
    }
}
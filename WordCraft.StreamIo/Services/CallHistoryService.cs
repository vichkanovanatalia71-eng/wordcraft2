using Microsoft.EntityFrameworkCore;
using WordCraft.Constants.Enums;
using WordCraft.Data.Access.Repositories.Calls;
using WordCraft.Data.Models.Calls;
using WordCraft.Exceptions.Exceptions;
using WordCraft.Models.Calls;
using WordCraft.Orders.Services;

namespace WordCraft.StreamIo.Services;

public class CallHistoryService : ICallHistoryService
{
    private readonly ICallsRepository _callsRepository;
    private readonly IOrderService _orderService;
    
    public CallHistoryService(ICallsRepository callsRepository, IOrderService orderService)
    {
        _callsRepository = callsRepository;
        _orderService = orderService;
    }

    public async Task AddCallHistory(StartCallRequest request)
    {
        var call = await _callsRepository.GetAllCallHistories()
            .Where(s => s.UniqueId == request.UniqueId)
            .FirstOrDefaultAsync();

        if (call != null)
        {
            throw new BadRequestException("call already started", "9011");
        }
        
        var callHistory = new CallHistory()
        {
            OrderId = request.OrderId,
            GuestId = request.GuestId,
            ReceiverId = request.ReceiverId,
            RequesterId = request.RequesterId,
            StatusId = (byte)CallStatuses.Created,
            UniqueId = request.UniqueId
        };
        
        await _callsRepository.AddCallHistoryAsync(callHistory);
    }

    public async Task UpdateCallStatus(Guid userId, UpdateCallStatusRequest request)
    {
        var callHistory = await _callsRepository.GetAllCallHistories()
            .Where(s => s.UniqueId == request.UniqueId)
            .FirstOrDefaultAsync();

        if (callHistory == null)
        {
            throw new BadRequestException("Wrong unique id", "9010");
        }

        switch (request.StatusId)
        {
            case (byte)CallUpdateStatuses.Accepted:
                callHistory.StatusId = (byte)CallStatuses.Active;
                break;
            case (byte)CallUpdateStatuses.Canceled:
                callHistory.StatusId = (byte)CallStatuses.Canceled;
                break;
            case (byte)CallUpdateStatuses.Finished:
                if (callHistory.RequesterId == userId)
                {
                    callHistory.StatusId = (byte)CallStatuses.FinishedByRequester;
                }
                else if (callHistory.ReceiverId == userId)
                {
                    callHistory.StatusId = (byte)CallStatuses.FinishedByReceiver;
                }
                else
                {
                    // if there is an error or something went wrong, we set just finished status
                    callHistory.StatusId = (byte)CallStatuses.Finished;
                }
                
                // if somebody finishes call, then we need to archive order if it is possible
                if (callHistory.OrderId != null)
                {
                    await _orderService.ArchiveOrderAsync(userId, (int)callHistory.OrderId);
                }
                
                callHistory.FinishedAt = DateTime.UtcNow;
                
                break;
        }
        
        callHistory.Comment = request.Comment;

        await _callsRepository.UpdateCallHistoryAsync(callHistory);
    }
}
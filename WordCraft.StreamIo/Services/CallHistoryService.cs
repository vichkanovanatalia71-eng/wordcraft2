using System.Linq.Expressions;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using WordCraft.Constants.Enums;
using WordCraft.Data.Access.Repositories.Calls;
using WordCraft.Data.Models.Calls;
using WordCraft.Exceptions.Exceptions;
using WordCraft.Extensions.Pagination;
using WordCraft.Models.Calls;
using WordCraft.Models.Calls.Dto;
using WordCraft.Models.Pagination;
using WordCraft.Orders.Services;

namespace WordCraft.StreamIo.Services;

public class CallHistoryService : ICallHistoryService
{
    private readonly ICallsRepository _callsRepository;
    private readonly IOrderService _orderService;
    private readonly IMapper _mapper;
    
    public CallHistoryService(ICallsRepository callsRepository, IOrderService orderService, IMapper mapper)
    {
        _callsRepository = callsRepository;
        _orderService = orderService;
        _mapper = mapper;
    }

    public async Task<PaginatedList<UserCallHistoryDto>> GetUserCallHistoryListAsync(Guid userId, PaginatedListRequest request)
    {
        var query = _callsRepository.GetAllCallHistories()
            .Where(s => s.RequesterId == userId || s.ReceiverId == userId || s.GuestId == userId)
            .OrderByDescending(d => d.UpdatedAt);
        
        var list = await query.ToPaginatedListAsync(request.PageIndex, request.PageSize);
        var mappedList = _mapper.Map<PaginatedList<UserCallHistoryDto>>(list);

        foreach (var item in mappedList.Items)
        {
            item.Status = Enum.GetName(typeof(CallStatuses), item.StatusId);
            
            if (item.RequesterId == userId)
            {
                item.User = item.Receiver;
            } 
            else if (item.ReceiverId == userId)
            {
                item.User = item.Requester;
            }
            else
            {
                item.User = item.Requester;
            }
        }
        
        return mappedList;
    }

    public async Task<PaginatedList<CallCancellationDto>> GetCanceledTranslationsAsync(PaginatedListCallHistoryRequest request)
    {
        var query = _callsRepository.GetAllCallHistories()
            .Where(s => s.StatusId == (int)CallStatuses.Canceled && s.OrderId != null);
        
        request.SearchString ??= "";
        query = query
            .Where(u => u.RequesterUser.UserName.ToLower().Contains(request.SearchString.ToLower()) 
                        || u.ReceiverUser.UserName.ToLower().Contains(request.SearchString.ToLower()));
        
        if (request.StartAt.HasValue)
        {
            query = query.Where(u => request.StartAt <= u.UpdatedAt);
        }
        if (request.FinishedAt.HasValue)
        {
            query = query.Where(u => request.FinishedAt >= u.UpdatedAt);
        }
        
        // translator, date
        if (!string.IsNullOrEmpty(request.OrderField))
        {
            var orderMappings = new Dictionary<string, Expression<Func<CallHistory, object>>>(StringComparer.CurrentCultureIgnoreCase)
            {
                { "translator", u => u.RequesterId },
                { "date", u => u.UpdatedAt! }
            };
            if (orderMappings.TryGetValue(request.OrderField, out var orderByExpression))
            {
                query = request.OrderDirection.Equals("DESC", StringComparison.CurrentCultureIgnoreCase)
                    ? query.OrderByDescending(orderByExpression)
                    : query.OrderBy(orderByExpression);
            }
        } 
        
        var list = await query.ToPaginatedListAsync(request.PageIndex, request.PageSize);
        var mappedList = _mapper.Map<PaginatedList<CallCancellationDto>>(list);
        
        return mappedList;
    }

    public async Task<PaginatedList<CallHistoryDto>> GetCallTranslationHistoryListAsync(PaginatedListCallHistoryRequest request)
    {
        var finishedStatuses = new List<int>()
        {
            (int)CallStatuses.Finished, (int)CallStatuses.FinishedByRequester, (int)CallStatuses.FinishedByReceiver
        };
        var query = _callsRepository.GetAllCallHistories()
            .Where(s => finishedStatuses.Contains(s.StatusId));
        
        request.SearchString ??= "";
        query = query
            .Where(u => u.RequesterUser.UserName.ToLower().Contains(request.SearchString.ToLower()) 
                        || u.ReceiverUser.UserName.ToLower().Contains(request.SearchString.ToLower()));

        if (request.StartAt.HasValue)
        {
            query = query.Where(u => request.StartAt <= u.FinishedAt);
        }
        if (request.FinishedAt.HasValue)
        {
            query = query.Where(u => request.FinishedAt >= u.FinishedAt);
        }
        
        // client, translator, date
        if (!string.IsNullOrEmpty(request.OrderField))
        {
            var orderMappings = new Dictionary<string, Expression<Func<CallHistory, object>>>(StringComparer.CurrentCultureIgnoreCase)
            {
                { "client", u => u.ReceiverId },
                { "translator", u => u.RequesterId },
                { "date", u => u.FinishedAt! }
            };
            if (orderMappings.TryGetValue(request.OrderField, out var orderByExpression))
            {
                query = request.OrderDirection.Equals("DESC", StringComparison.CurrentCultureIgnoreCase)
                    ? query.OrderByDescending(orderByExpression)
                    : query.OrderBy(orderByExpression);
            }
        } 
        
        var list = await query.ToPaginatedListAsync(request.PageIndex, request.PageSize);
        var mappedList = _mapper.Map<PaginatedList<CallHistoryDto>>(list);

        foreach (var item in mappedList.Items)
        {
            if (item.StatusId == (int)CallStatuses.Finished)
            {
                item.FinishedBy = "";
            }
            else if (item.Translator.Id == item.ReceiverId && item.StatusId == (int)CallStatuses.FinishedByReceiver)
            {
                if (item.OrderId == null)
                {
                    item.FinishedBy = "Клієнт";
                }
                item.FinishedBy = "Перекладач";
            }
            else if (item.Translator.Id == item.RequesterId && item.StatusId == (int)CallStatuses.FinishedByRequester)
            {
                if (item.OrderId == null)
                {
                    item.FinishedBy = "Клієнт";
                }
                item.FinishedBy = "Перекладач";
            }
            else
            {
                item.FinishedBy = "Клієнт";
            }
            
            item.CallDuration = (TimeSpan)(item.FinishedAt - item.CreatedAt)!;
        }
        return mappedList;
    }
    
    public async Task AddCallHistory(StartCallRequest request)
    {
        var call = await _callsRepository.GetAllCallHistories()
            .Where(s => s.UniqueId == request.UniqueId)
            .FirstOrDefaultAsync();

        if (call != null)
        {
            throw new BadRequestException("Дзвінок уже розпочато", "9011");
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
            throw new BadRequestException("Не вірний uniqueId", "9010");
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
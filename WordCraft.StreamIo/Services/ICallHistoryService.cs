using WordCraft.Extensions.Pagination;
using WordCraft.Models.Calls;
using WordCraft.Models.Calls.Dto;
using WordCraft.Models.Pagination;

namespace WordCraft.StreamIo.Services;

public interface ICallHistoryService
{
    Task AddCallHistory(StartCallRequest request);

    Task UpdateCallStatus(Guid userId, UpdateCallStatusRequest request);
    Task<PaginatedList<UserCallHistoryDto>> GetUserCallHistoryListAsync(Guid userId, PaginatedListRequest request);
    Task<PaginatedList<CallHistoryDto>> GetCallTranslationHistoryListAsync(PaginatedListCallHistoryRequest request);
    Task<PaginatedList<CallCancellationDto>> GetCanceledTranslationsAsync(PaginatedListCallHistoryRequest request);
}
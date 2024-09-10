namespace WordCraft.Models.Pagination;

public class PaginatedListCallHistoryRequest : PaginatedListRequest
{
    public string? SearchString { get; set; }
    public DateTime? StartAt { get; set; }
    public DateTime? FinishedAt { get; set; }
    
    
    public string OrderDirection { get; set; }
    public string? OrderField { get; set; }
}
namespace WordCraft.Models.Pagination;

public class PaginatedListSearchRequest : PaginatedListRequest
{
    public string? SearchString { get; set; }
    public string OrderDirection { get; set; }
}
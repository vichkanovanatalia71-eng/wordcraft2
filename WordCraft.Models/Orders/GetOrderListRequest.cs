using WordCraft.Models.Pagination;

namespace WordCraft.Models.Orders;

public class GetOrderListRequest : PaginatedListRequest
{
    public bool IsArchived { get; set; }
}
using WordCraft.Models.Pagination;

namespace WordCraft.Models.Company;

public class CompanyWorkersSearchRequest : PaginatedListSearchRequest
{
    public int CompanyId { get; set; }
}
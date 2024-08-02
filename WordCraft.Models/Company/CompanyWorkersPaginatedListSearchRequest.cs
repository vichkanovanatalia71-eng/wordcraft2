using WordCraft.Models.Pagination;

namespace WordCraft.Models.Company;

public class CompanyWorkersSearchRequest : PaginatedListSearchRequest
{
    public Guid CompanyId { get; set; }
}
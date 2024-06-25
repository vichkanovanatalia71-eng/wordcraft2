namespace WordCraft.Models.Pagination;

/// <summary>
/// Represents a request for a paginated list.
/// </summary>
public class PaginatedListRequest
{
    /// <summary>
    /// Gets or sets the index of the page being requested.
    /// Default value is 1.
    /// </summary>
    public int PageIndex { get; set; } = 1;
    
    /// <summary>
    /// Gets or sets the number of items to be returned in each page.
    /// Default value is 10.
    /// </summary>
    public int PageSize { get; set; } = 10;
}
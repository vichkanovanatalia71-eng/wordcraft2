using WordCraft.Models.Pagination;

namespace WordCraft.Models.Notification;

public class GetNotificationListRequest : PaginatedListRequest
{
    public bool? IsFinished { get; set; }
    public byte? NotificationType { get; set; }
    public string? SearchString { get; set; }
    
    public string OrderDirection { get; set; }
    public string? OrderField { get; set; }
}
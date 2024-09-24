using WordCraft.Data.DbContexts;
using WordCraft.Data.Models.Notifications;

namespace WordCraft.Data.Access.Repositories.Notifications;

public class NotificationRepository : INotificationRepository
{
    private readonly WordCraftDbContext _context;

    public NotificationRepository(WordCraftDbContext context)
    {
        _context = context;
    }

    public IQueryable<Notification> GetAllNotifications()
    {
        return _context.Notification;
    }
    
    public IQueryable<Notification> GetNotificationById(Guid notificationId)
    {
        return _context.Notification.Where(n => n.Id == notificationId);
    }
    
    public async Task AddNotificationAsync(Notification notification)
    {
        await _context.AddAsync(notification);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateNotificationAsync(Notification notification)
    {
        _context.Update(notification);
        await _context.SaveChangesAsync();
    }
    
    public async Task RemoveNotificationAsync(Notification notification)
    {
        _context.Remove(notification);
        await _context.SaveChangesAsync();
    }
}

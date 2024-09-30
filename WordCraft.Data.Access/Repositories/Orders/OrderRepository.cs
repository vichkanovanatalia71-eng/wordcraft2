using WordCraft.Data.DbContexts;
using WordCraft.Data.Models.Orders;

namespace WordCraft.Data.Access.Repositories.Orders;

public class OrderRepository : IOrderRepository
{
    private readonly WordCraftDbContext _context;
    
    public OrderRepository(WordCraftDbContext context)
    {
        _context = context;
    }
    
    public IQueryable<Order> GetAllOrders()
    {
        return _context.Orders;
    }

    public IQueryable<Order> GetOrderById(int orderId)
    {
        return _context.Orders.Where(o => o.Id == orderId);
    }
    
    public IQueryable<Order> GetAllTranslatorOrders(Guid translatorId)
    {
        return _context.Orders.Where(o => o.TranslatorId == translatorId);
    }
    
    public IQueryable<Order> GetAllUserOrders(Guid userId)
    {
        return _context.Orders.Where(o => o.UserId == userId);
    }
    
    public async Task AddOrderAsync(Order order)
    {
        await _context.AddAsync(order);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateOrderAsync(Order order)
    {
        _context.Update(order);
        await _context.SaveChangesAsync();
    }
    public async Task UpdateOrdersAsync(List<Order> orders)
    {
        _context.UpdateRange(orders);
        await _context.SaveChangesAsync();
    }
}
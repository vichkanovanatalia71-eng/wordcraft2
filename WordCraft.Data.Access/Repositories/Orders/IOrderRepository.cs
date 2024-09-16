using WordCraft.Data.Models.Orders;

namespace WordCraft.Data.Access.Repositories.Orders;

public interface IOrderRepository
{
    IQueryable<Order> GetAllOrders();
    IQueryable<Order> GetOrderById(int orderId);
    IQueryable<Order> GetAllTranslatorOrders(Guid translatorId);
    IQueryable<Order> GetAllUserOrders(Guid userId);
    Task AddOrderAsync(Order order);
    Task UpdateOrderAsync(Order order);
    Task UpdateOrdersAsync(List<Order> orders);
}
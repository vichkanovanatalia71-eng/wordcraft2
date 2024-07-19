using WordCraft.Constants.Enums;
using WordCraft.Extensions.Pagination;
using WordCraft.Models.Orders;
using WordCraft.Models.Orders.Dto;

namespace WordCraft.Orders.Services;

public interface IOrderService
{
    Task<PaginatedList<OrderDto>> GetOrderListByUserIdAndRolesAsync(Guid userId, List<Roles>? rolesList,
        GetOrderListRequest request);

    Task<OrderDto> AddOrderAsync(Guid userId, List<Roles>? rolesList, AddOrderRequest request);
    Task<bool> ArchiveOrderAsync(Guid userId, int orderId);
}
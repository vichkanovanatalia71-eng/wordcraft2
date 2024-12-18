using AutoMapper;
using Microsoft.EntityFrameworkCore;
using WordCraft.Constants;
using WordCraft.Constants.Enums;
using WordCraft.Data.Access.Repositories.Orders;
using WordCraft.Data.Access.Repositories.Users;
using WordCraft.Data.Models.Orders;
using WordCraft.Exceptions.Exceptions;
using WordCraft.Extensions.Pagination;
using WordCraft.Models.Orders;
using WordCraft.Models.Orders.Dto;
using WordCraft.Models.RabbitMq;
using WordCraft.RabbitMq.Services;

namespace WordCraft.Orders.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly IUserRepository _userRepository;
    private readonly IRabbitMqService _rabbitMqService;
    private readonly IMapper _mapper;
    
    public OrderService(IOrderRepository orderRepository, IUserRepository userRepository, IMapper mapper, IRabbitMqService rabbitMqService)
    {
        _orderRepository = orderRepository;
        _userRepository = userRepository;
        _mapper = mapper;
        _rabbitMqService = rabbitMqService;
    }

    public async Task<PaginatedList<OrderDto>> GetOrderListByUserIdAndRolesAsync(Guid userId, List<Roles>? rolesList, GetOrderListRequest request)
    {
        var ordersOld = rolesList!.Contains(Roles.Translator)
            ? await _orderRepository.GetAllTranslatorOrders(userId).Where(s => s.IsArchived == false && s.OrderDate.AddMinutes(15) < DateTime.UtcNow).ToListAsync()
            : await _orderRepository.GetAllUserOrders(userId).Where(s => s.IsArchived == false &&  s.OrderDate.AddMinutes(15) < DateTime.UtcNow).ToListAsync();

        foreach (var order in ordersOld)
        {
            order.IsManuallyArchived = true;
        }
        await _orderRepository.UpdateOrdersAsync(ordersOld);
        
        var orders = rolesList!.Contains(Roles.Translator)
            ? _orderRepository.GetAllTranslatorOrders(userId).Where(s => s.IsArchived == request.IsArchived)
            : _orderRepository.GetAllUserOrders(userId).Where(s => s.IsArchived == request.IsArchived);
        
        var paginatedOrderList = await orders.ToPaginatedListAsync(request.PageIndex, request.PageSize);
        
        var orderListDto = _mapper.Map<PaginatedList<OrderDto>>(paginatedOrderList);
        return orderListDto;
    }

    public async Task<OrderDto> AddOrderAsync(Guid userId, List<Roles>? rolesList, AddOrderRequest request)
    {
        if (rolesList!.Contains(Roles.Translator))
        {
            throw new BadRequestException("Перекладачі не можуть створювати заявки");
        }
        var user = await _userRepository.GetUserByGuidAsync(userId);
        if (user == null)
        {
            throw new BadRequestException("Не вірний користувач");
        }
        
        
        const int orderDurationInMinutes = 15;
        var endTime = request.OrderDate.AddMinutes(15);
        var availableUsers = await _userRepository.GetAvailableTranslatorsAsync(request.OrderDate, endTime, orderDurationInMinutes, (int)Roles.Translator)
            .Where(u => u.Disabled == false)
            .Select(s => s.Id)
            .ToListAsync();
        
        if (availableUsers.Count == 0)
        {
            availableUsers = await _userRepository.GetAllUsersByRoleAsync((int)Roles.Translator)
                .Where(u => u.Disabled == false)
                .Select(s => s.Id)
                .ToListAsync();
        }

        if (availableUsers.Count == 0)
        {
            throw new BadRequestException("Перекладачі поки що відсутні");
        }

        var random = new Random();
        var randomTranslatorId = availableUsers[random.Next(availableUsers.Count)];
        
        
        var newOrder = new Order()
        {
            Comment = request.Comment,
            UserId = userId,
            TranslatorId = randomTranslatorId,
            OrderDate = request.OrderDate
        };

        await _orderRepository.AddOrderAsync(newOrder);
        
        if (newOrder.OrderDate < CronJobStartAt.EndOfDay() && (newOrder.OrderDate - DateTime.UtcNow).TotalMinutes > 5)
        {
            var rabbitMessage = new RabbitMqMessage()
            {
                Message = "Ваш дзвінок почнеться через 5 хвилин.",
                SendToUsersList = [newOrder.UserId, newOrder.TranslatorId]
            };
            await _rabbitMqService.SendMessage(rabbitMessage, (newOrder.OrderDate - DateTime.UtcNow).Add(TimeSpan.FromMinutes(-5)));
        }
            
        return _mapper.Map<OrderDto>(newOrder);
    }

    public async Task<bool> ArchiveOrderAsync(Guid userId, int orderId)
    {
        var user = await _userRepository.GetUserByGuidAsync(userId);
        if (user == null)
        {
            throw new BadRequestException("Не вірний користувач", "9014");
        }

        var order = await _orderRepository.GetOrderById(orderId).FirstOrDefaultAsync();
        if (order == null)
        {
            throw new BadRequestException("Не вірна заявка","9013");
        }

        if (order.TranslatorId != userId && order.UserId != userId)
        {
            throw new BadRequestException("Не вірна заявка", "9012");
        }

        order.IsManuallyArchived = true;

        await _orderRepository.UpdateOrderAsync(order);
        return true;
    }
}
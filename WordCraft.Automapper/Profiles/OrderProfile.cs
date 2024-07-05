using AutoMapper;
using WordCraft.Data.Models.Orders;
using WordCraft.Models.Orders.Dto;

namespace WordCraft.Automapper.Profiles;

public class OrderProfile : Profile
{
    public OrderProfile()
    {
        CreateMap<Order, OrderDto>().ReverseMap();
    }
}
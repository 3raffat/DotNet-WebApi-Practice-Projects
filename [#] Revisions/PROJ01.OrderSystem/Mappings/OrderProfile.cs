using AutoMapper;
using PROJ01.OrderSystem.Dtos.Requests;
using PROJ01.OrderSystem.Dtos.Responses;
using PROJ01.OrderSystem.Models;

namespace PROJ01.OrderSystem.Mappings;

public sealed class OrderProfile : Profile
{
    public OrderProfile()
    {
        CreateMap<CreateOrderRequest, Order>()
        .ForMember(x => x.Id, z => z.MapFrom(_ => Guid.NewGuid()))
        .ForMember(x => x.TotalAmount, z => z.MapFrom(z => z.Items.Sum(i => i.Quantity * i.UnitPrice)));

        CreateMap<CreateOrderItemRequest, OrderItem>()
         .ForMember(x => x.Id, z => z.MapFrom(_ => Guid.NewGuid()))
         .ForMember(x => x.Product, z => z.Ignore());

        CreateMap<Order, OrderResponse>();
        CreateMap<OrderItem, OrderItemResponse>()
        .ForMember(x => x.ProductName, z => z.MapFrom(x => x.Product.Name));

        CreateMap<UpdateOrderRequest, Order>()
            .ForMember(x => x.TotalAmount, z => z.MapFrom(z => z.Items.Sum(i => i.Quantity * i.UnitPrice)));

        CreateMap<UpdateOrderItemRequest, OrderItem>()
        .ForMember(x => x.Product, z => z.Ignore());

    }
}
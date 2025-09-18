using AutoMapper;
using PROJ01.OrderSystem.Dtos.Requests;
using PROJ01.OrderSystem.Dtos.Responses;
using PROJ01.OrderSystem.Models;

namespace PROJ01.OrderSystem.Mappings;

public sealed class ProductProfile : Profile
{
    public ProductProfile()
    {
        CreateMap<CreateProductRequest, Product>()
        .ForMember(x => x.Id, z => z.MapFrom(_ => Guid.NewGuid())).ReverseMap();

        CreateMap<UpdateProductRequest, Product>()
        .ForMember(x => x.Id, z => z.Ignore()).ReverseMap();

        CreateMap<ProductResponse, Product>().ReverseMap();
    }
}
using AutoMapper;
using Talabat.core.Entites;
using Talabat.core.Entites.Order_Aggregate;
using TalabatAPI.DTOs;

namespace TalabatAPI.Helpers
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Product, ProductDto>()
                .ForMember(d => d.Brand, o => o.MapFrom(s => s.ProductBrand.Name))
                .ForMember(d => d.Category, o => o.MapFrom(s => s.ProductCategory.Name))
                .ForMember(d => d.PictureUrl, o => o.MapFrom<PictureUrlResolver>())
                .ForMember(d => d.AverageRating, o => o.MapFrom(s => s.AverageRating));

            CreateMap<Talabat.core.Entites.Identity.Address, AddressDto>().ReverseMap();
            CreateMap<Talabat.core.Entites.Order_Aggregate.Address, AddressDto>().ReverseMap();

            CreateMap<BasketItem, BasketItemDto>();
            CreateMap<Basket, BasketDtoResponse>();

            CreateMap<Order, OrderToReturnDto>()
                .ForMember(d => d.ID, o => o.MapFrom(s => s.Id))
                .ForMember(d => d.DeliveryMethod, o => o.MapFrom(s => s.DeliveryMethod != null ? s.DeliveryMethod.ShortName : "Standard"))
                .ForMember(d => d.ShippingPrice, o => o.MapFrom(s => s.DeliveryMethod != null ? s.DeliveryMethod.Cost : 0m))
                .ForMember(d => d.Status, o => o.MapFrom(s => s.Status.ToString()))
                .ForMember(d => d.PaymentType, o => o.MapFrom(s => s.PaymentType.ToString()))
                .ForMember(d => d.PaymentStatus, o => o.MapFrom(s => s.PaymentStatus.ToString()))
                .ForMember(d => d.Total, o => o.MapFrom(s => s.GetTotal())).ReverseMap();

            CreateMap<Talabat.core.Entites.Order_Aggregate.OrderItem, OrderItemDto>()
                .ForMember(d => d.ProductId, o => o.MapFrom(s => s.ItemOrdered != null ? s.ItemOrdered.ProductId : Guid.Empty))
                .ForMember(d => d.ProductName, o => o.MapFrom(s => s.ItemOrdered != null ? s.ItemOrdered.ProductName : "Unknown"))
                .ForMember(d => d.PictureUrl, o => o.MapFrom<OrderItemUrlResolver>()).ReverseMap();
        }
    }
}
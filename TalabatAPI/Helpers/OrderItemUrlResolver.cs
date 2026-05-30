using AutoMapper;
using Microsoft.Extensions.Configuration;
using Talabat.core.Entites.Order_Aggregate;
using TalabatAPI.DTOs;

namespace TalabatAPI.Helpers
{
    public class OrderItemUrlResolver : IValueResolver<OrderItem, OrderItemDto, string>
    {
        private readonly IConfiguration _config;

        public OrderItemUrlResolver(IConfiguration config)
        {
            _config = config;
        }

        public string Resolve(OrderItem source, OrderItemDto destination, string destMember, ResolutionContext context)
        {
            if (!string.IsNullOrEmpty(source.ItemOrdered.PictureUrl))
                return $"{_config["ApiBaseUrl"]}{source.ItemOrdered.PictureUrl}";
            
            return string.Empty;
        }
    }
}

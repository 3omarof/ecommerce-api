using AutoMapper;
using AutoMapper.Execution;
using Talabat.core.Entites;
using TalabatAPI.DTOs;

namespace TalabatAPI.Helpers
{
    public class PictureUrlResolver : IValueResolver<Product, ProductDto, string>
    {
        private readonly IConfiguration _config;

        public PictureUrlResolver(IConfiguration config)
        {
            _config = config;
        }
        public string Resolve(Product source, ProductDto destination, string destMember, ResolutionContext context)
        {
            if (!string.IsNullOrEmpty(source.PictureUrl))
                return $"{_config["ApiBaseUrl"]}{source.PictureUrl}";
            return null;

        }
    }
}

using AutoMapper;
using SloganSAP.API.Models;
using SloganSAP.API.Models.DTOs;

namespace SloganSAP.API.MappingProfiles
{
    public class ProductProfile : Profile
    {
        public ProductProfile()
        {
            CreateMap<Product, ProductDTO>().ReverseMap();
        }
    }
}

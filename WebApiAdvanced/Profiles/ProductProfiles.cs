using AutoMapper;
using WebApiAdvanced.Entities;
using WebApiAdvanced.Entities.DTOs.CategoryDTOs;
using WebApiAdvanced.Entities.DTOs.ProductDTOs;

namespace WebApiAdvanced.Profiles
{
    public class ProductProfiles:Profile
    {
        public ProductProfiles() 
        {
            CreateMap<Product, GetProductDto>().ReverseMap(); //menbe+kocurme
            CreateMap<Product, CreatedCategoryDto>();
            CreateMap<UpdateProductDto, Product>().ReverseMap();
            CreateMap<CreatedCategoryDto, Product>();
        }
    }
}

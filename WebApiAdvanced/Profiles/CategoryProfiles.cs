using AutoMapper;
using WebApiAdvanced.Entities;
using WebApiAdvanced.Entities.DTOs.CategoryDTOs;
using WebApiAdvanced.Entities.DTOs.ProductDTOs;
namespace WebApiAdvanced.Profiles
{
    public class CategoryProfiles:Profile
    {
        public CategoryProfiles()
        {
            CreateMap<Category, GetCategoryDto>(); //menbe+kocurme
            CreateMap<Category, UpdateCategoryDto>();
            CreateMap<UpdateCategoryDto, Category>();
            CreateMap<Category, CreatedCategoryDto>().ReverseMap();
            

        }
    }
}

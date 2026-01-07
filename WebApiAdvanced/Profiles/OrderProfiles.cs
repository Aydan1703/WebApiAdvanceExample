using AutoMapper;
using WebApiAdvanced.Entities;
using WebApiAdvanced.Entities.DTOs.CategoryDTOs;
using WebApiAdvanced.Entities.DTOs.OrderDTOs;

namespace WebApiAdvanced.Profiles
{
    public class OrderProfiles : Profile
    {
        public OrderProfiles()
        {
            CreateMap<Order, GetOrderDto>(); //menbe+kocurme
            CreateMap<Order, UpdatedOrderDto>();
            CreateMap<UpdatedOrderDto, Order>();

        }
    }
}

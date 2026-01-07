using AutoMapper;
using WebApiAdvanced.Entities.Auth;
using WebApiAdvanced.Entities.DTOs.AuthDTOs;

namespace WebApiAdvanced.Profiles
{
    public class AuthProfiles:Profile
    {
        public AuthProfiles() 
        {
            CreateMap<RegisterDto, AppUser<Guid>>();
        }
    }
}

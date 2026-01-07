using Microsoft.AspNetCore.Identity;

namespace WebApiAdvanced.Entities.Auth
{
    public class AppUser<Guid>:IdentityUser
    {
        public string FullName { get; set; }
    }
}

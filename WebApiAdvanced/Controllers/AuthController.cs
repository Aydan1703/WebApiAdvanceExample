using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using WebApiAdvanced.Entities.Auth;
using WebApiAdvanced.Entities.DTOs.AuthDTOs;

namespace WebApiAdvanced.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<AppUser<Guid>> _usermanager;
        private readonly RoleManager<IdentityRole> _rolemanager;
        IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly TokenOption _tokenOption;

        public AuthController(UserManager<AppUser<Guid>> usermanager, RoleManager<IdentityRole> rolemanager, IMapper mapper, IConfiguration config)
        {
            _usermanager = usermanager;
            _rolemanager = rolemanager;
            _mapper = mapper;
            _config = config;
            _tokenOption = _config.GetSection("TokenOptions").Get<TokenOption>();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterDto register)
        {
            var user = _mapper.Map<AppUser<Guid>>(register);
            var resultUser = await _usermanager.CreateAsync(user, register.Password);
            if (!resultUser.Succeeded)
            {
                return BadRequest(new { errors = resultUser.Errors, Code = 400 });
            }
            await _rolemanager.CreateAsync(new IdentityRole("User"));
            var resultRole = await _usermanager.AddToRoleAsync(user, "User");
            if (!resultRole.Succeeded)
            {
                return BadRequest(new { errors = resultRole.Errors, Code = 400 });
            }
            return Ok(new
            {
                Message = "User registered successfully",
                Code = 200
            });
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginDto login)
        {
            AppUser<Guid> user = await _usermanager.FindByNameAsync(login.UserName);
            if (user is null)
            {
                return NotFound();
            }
            bool isValidPassword = await _usermanager.CheckPasswordAsync(user, login.Password);
            if (!isValidPassword)
            {
                return Unauthorized();
            }
            SymmetricSecurityKey securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_tokenOption.SecurityKey));
            SigningCredentials signingCredentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha512Signature);
            JwtHeader header = new JwtHeader(signingCredentials);

            List<Claim> claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier,user.Id.ToString()),
                new Claim(ClaimTypes.Name,user.UserName),
                new Claim(ClaimTypes.Email,user.Email),
                new Claim("FullName",user.FullName),
            };
            foreach (var userRole in await _usermanager.GetRolesAsync(user))
            {
                claims.Add(new Claim(ClaimTypes.Role, userRole));
            }
            JwtPayload payload = new JwtPayload(audience: _tokenOption.Audience, issuer: _tokenOption.Issuer, claims: claims, expires: DateTime.UtcNow.AddMinutes(_tokenOption.AccessTokenExpiration), notBefore: DateTime.UtcNow);
            JwtSecurityToken token = new JwtSecurityToken(header, payload);
            JwtSecurityTokenHandler handler = new JwtSecurityTokenHandler();
            string jwt=handler.WriteToken(token);
            return Ok(new
            {
                Token = jwt,
                StatusCode=200,
                Expires=_tokenOption.AccessTokenExpiration
            });
        }
    }
}

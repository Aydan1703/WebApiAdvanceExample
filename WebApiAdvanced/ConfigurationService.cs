using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using WebApiAdvanced.DAL.EfCore;
using WebApiAdvanced.DAL.UnitOfWork.Abstract;
using WebApiAdvanced.DAL.UnitOfWork.Concrete;
using WebApiAdvanced.Entities.Auth;

namespace WebApiAdvanced
{
    public static class ConfigurationService
    {
        public static IServiceCollection AddConfigurationService(this IServiceCollection services,IConfiguration configuration)
        {
            services.AddControllers().AddFluentValidation(opt =>
            {
                opt.RegisterValidatorsFromAssembly(Assembly.GetExecutingAssembly());
                opt.ImplicitlyValidateChildProperties = true;
                opt.ImplicitlyValidateRootCollectionElements = true;
            });
            services.AddFluentValidationAutoValidation().AddFluentValidationClientsideAdapters();
            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            
            services.AddSwaggerGen();
            services.AddDbContext<WebApiAdvancedDbContext>(opt =>
            {
                opt.UseSqlServer(configuration.GetConnectionString("Default"));
            }
            );
            services.AddAutoMapper(Assembly.GetExecutingAssembly());
            services.AddIdentity<AppUser<Guid>, IdentityRole>().AddEntityFrameworkStores<WebApiAdvancedDbContext>().AddDefaultTokenProviders();
            services.AddAuthentication(opt =>
            {
                opt.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                opt.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                opt.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            }
            ).AddJwtBearer(opt =>
            {
                var tokenOption = configuration.GetSection("TokenOptions").Get<TokenOption>();
                opt.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidIssuer = tokenOption.Issuer,
                    ValidAudience = tokenOption.Audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(tokenOption.SecurityKey)),
                    ClockSkew = TimeSpan.Zero

                };
            });



            //builder.Services.AddScoped<ICategoryRepository, EfCategoryRepository>();//--RepPattern
            services.AddScoped<IUnitOfWork, UnitOfWork>();





            return services;
        }
    }
}

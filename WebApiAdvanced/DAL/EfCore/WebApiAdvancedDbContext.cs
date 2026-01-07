using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using WebApiAdvanced.Controllers;
using WebApiAdvanced.Entities;
using WebApiAdvanced.Entities.Auth;

namespace WebApiAdvanced.DAL.EfCore;

public class WebApiAdvancedDbContext:IdentityDbContext<AppUser<Guid>>
{
    public WebApiAdvancedDbContext(DbContextOptions<WebApiAdvancedDbContext> options) : base(options) { }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        //modelBuilder
        //    .Entity<Category>()
        //    .Property(c=>c.Name)
        //    .IsRequired()
        //    .HasMaxLength(100);


        //modelBuilder.ApplyConfigurationsFromAssembly(typeof(WebApiAdvancedDbContext).Assembly);
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        base.OnModelCreating(modelBuilder);
    }
    public DbSet<Product> Products { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<AppUser<Guid>> AppUsers { get; set; }

}

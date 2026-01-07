using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApiAdvanced.Entities;

namespace WebApiAdvanced.DAL.Configurations
{
    public class OrderConfigurations : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.Property(o => o.Name)
            .IsRequired()
            .HasMaxLength(200);
            builder.Property(o=> o.Description)
                .HasMaxLength(100)
                .HasDefaultValue("OrderByXXX");
        }
    }
}

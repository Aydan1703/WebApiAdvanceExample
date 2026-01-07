using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApiAdvanced.Entities;

namespace WebApiAdvanced.DAL.Configurations
{
    public class OrderItemConfigurations : IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {
            builder.Property(ot => ot.Price)
                .HasDefaultValue(0);
            builder.Property(ot => ot.Description)
                .HasMaxLength(500)
                .IsRequired(false);
            builder.Property(ot=> ot.Name)
                .IsRequired()
                 .HasMaxLength(100);

        }
    }
}

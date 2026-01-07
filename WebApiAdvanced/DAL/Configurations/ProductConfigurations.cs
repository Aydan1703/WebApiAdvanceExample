using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApiAdvanced.Entities;

namespace WebApiAdvanced.DAL.Configurations
{
    public class ProductConfigurations : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.Property(p => p.Price)
                .HasDefaultValue(0);
            builder.Property(P => P.Description)
                .HasMaxLength(500)
                .IsRequired(false);
            builder.Property(p => p.Name)
                .IsRequired()
                 .HasMaxLength(100);

        }
    }
}

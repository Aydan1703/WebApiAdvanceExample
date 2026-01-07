using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApiAdvanced.Entities;
namespace WebApiAdvanced.DAL.Configurations
{
    public class CategoryConfigurations : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(100);
            builder.Property(c => c.Description)
                .HasMaxLength(100)
                .HasDefaultValue("CategoryXXX");
        }
    }
}

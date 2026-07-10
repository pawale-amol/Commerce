using Commerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Commerce.Infrastructure.Persistence.Configurations;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.Property(c => c.Name).HasMaxLength(200);

        builder.Navigation(c => c.SubCategories)
            .HasField("_subCategories")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.Navigation(c => c.Products)
            .HasField("_products")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasOne(c => c.ParentCategory)
            .WithMany(c => c.SubCategories)
            .HasForeignKey(c => c.ParentCategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

using Commerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Commerce.Infrastructure.Persistence.Configurations;

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.OwnsOne(c => c.ShippingAddress);
        builder.OwnsOne(c => c.BillingAddress);

        builder.Property(c => c.Email).HasMaxLength(256);
        builder.HasIndex(c => c.Email).IsUnique();
    }
}

using Commerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Commerce.Infrastructure.Persistence.Configurations;

public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.OwnsOne(oi => oi.UnitPrice, unitPrice =>
        {
            unitPrice.Property(m => m.Amount).HasPrecision(18, 2);
            unitPrice.Property(m => m.Currency).HasMaxLength(3);
        });
        builder.Ignore(oi => oi.LineTotal);
    }
}

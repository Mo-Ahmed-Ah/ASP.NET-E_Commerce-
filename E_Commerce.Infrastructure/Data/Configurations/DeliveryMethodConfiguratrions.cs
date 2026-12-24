using E_Commerce.Domain.Entities.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_Commerce.Infrastructure.Data.Configurations;

public class DeliveryMethodConfiguratrions : IEntityTypeConfiguration<DeliveryMethod>
{
    public void Configure(EntityTypeBuilder<DeliveryMethod> builder)
    {
        builder.Property(d => d.ShortName).HasColumnType("varchar").HasMaxLength(50);
        builder.Property(d => d.Description).HasColumnType("varchar").HasMaxLength(100);
        builder.Property(d => d.DeliveryTime).HasColumnType("varchar").HasMaxLength(50);
        builder.Property(d => d.Cost).HasColumnType("decimal(8,2)");
    }
}

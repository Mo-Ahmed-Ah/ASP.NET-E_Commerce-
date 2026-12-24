using E_Commerce.Domain.Entities.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_Commerce.Infrastructure.Data.Configurations;

public class OrderItemConfigurations : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.Property(oi => oi.Price).HasColumnType("decimal(8,2)");
        builder.OwnsOne(oi => oi.Product, product =>
        {
            product.Property(p => p.ProductId).HasColumnName("ProductId");
            product.Property(p => p.ProductName).HasColumnName("ProductName").HasMaxLength(100);
            product.Property(p => p.PictureUrl).HasColumnName("PictureUrl").HasMaxLength(200);
        });
    }
}

using E_Commerce.Domain.Entities.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_Commerce.Infrastructure.Data.Configurations;

public class OrderConfigurations : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.HasMany(o => o.Items)
            .WithOne()
            .OnDelete(DeleteBehavior.Cascade);
        builder.Property(o => o.SubTotal).HasColumnType("decimal(8,2)");
        builder.OwnsOne(o => o.ShipToAddress, address =>
        {
            address.Property(a => a.City).HasColumnName("City").HasMaxLength(50);
            address.Property(a => a.Street).HasColumnName("Street").HasMaxLength(100);
            address.Property(a => a.Country).HasColumnName("Country").HasMaxLength(50);
            address.Property(a => a.FirstName).HasColumnName("FirstName").HasMaxLength(50);
            address.Property(a => a.LastName).HasColumnName("LastName").HasMaxLength(50);
        });
        builder.Property(o => o.Status)
            .HasConversion<string>()
            .HasMaxLength(50);
    }
}

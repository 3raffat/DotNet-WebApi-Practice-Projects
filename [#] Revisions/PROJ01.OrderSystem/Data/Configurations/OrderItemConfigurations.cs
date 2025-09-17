using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PROJ01.OrderSystem.Models;

namespace PROJ01.OrderSystem.Data.Configurations;

public sealed class OrderItemConfigurations : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.HasKey(x => x.Id);

        builder.HasOne(x => x.Order)
        .WithMany(x => x.Items)
        .HasForeignKey(x => x.OrderId)
        .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Product)
              .WithMany(x => x.OrderItems)
              .HasForeignKey(x => x.ProductId)
              .OnDelete(DeleteBehavior.Cascade);

        builder.Property(x => x.Quantity)
        .IsRequired()
        .HasDefaultValue(0);

        builder.ToTable(t => t.HasCheckConstraint("CK_Product_Quantity_Min", "[Quantity] >= 0"));


        builder.Property(x => x.UnitPrice)
        .IsRequired()
        .HasColumnType("decimal(18,2)");

    }
}
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PROJ01.OrderSystem.Models;

namespace PROJ01.OrderSystem.Data.Configurations;

public sealed class OrderConfigurations : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.HasKey(o => o.Id);

        builder.Property(o => o.CustomerName)
               .HasMaxLength(100)
               .IsRequired();

        builder.Property(o => o.TotalAmount)
               .HasColumnType("decimal(18,2)");

    }
}

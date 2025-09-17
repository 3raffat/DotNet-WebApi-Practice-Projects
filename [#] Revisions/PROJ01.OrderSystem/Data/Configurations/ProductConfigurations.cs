using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PROJ01.OrderSystem.Models;

namespace PROJ01.OrderSystem.Data.Configurations;

public sealed class ProductConfigurations : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
        .IsRequired()
        .HasMaxLength(20);


        builder.Property(x => x.Price)
        .IsRequired()
        .HasColumnType("decimal(18,2)");

    }
}
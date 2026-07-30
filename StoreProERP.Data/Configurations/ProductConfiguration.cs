using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StoreProERP.Data.Entities;

namespace StoreProERP.Data.Configurations;

public class ProductConfiguration
    : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");

        builder.HasKey(x => x.ProductId);

        builder.Property(x => x.ProductCode)
               .HasMaxLength(30)
               .IsRequired();

        builder.HasIndex(x => x.ProductCode)
               .IsUnique();

        builder.Property(x => x.ProductName)
               .HasMaxLength(150)
               .IsRequired();

        builder.Property(x => x.Barcode)
               .HasMaxLength(50);

        builder.Property(x => x.PurchasePrice)
               .HasColumnType("decimal(18,2)");

        builder.Property(x => x.SellingPrice)
               .HasColumnType("decimal(18,2)");

        builder.Property(x => x.CurrentStock)
               .HasColumnType("decimal(18,2)");

        builder.Property(x => x.ReorderLevel)
               .HasDefaultValue(0);

        builder.Property(x => x.CurrentStock)
               .HasDefaultValue(0);

        builder.Property(x => x.IsActive)
               .HasDefaultValue(true);

        builder.HasOne(x => x.Category)
               .WithMany(c => c.Products)
               .HasForeignKey(x => x.CategoryId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Brand)
               .WithMany()
               .HasForeignKey(x => x.BrandId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Unit)
               .WithMany()
               .HasForeignKey(x => x.UnitId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.Property(x => x.PurchasePrice)
       .HasPrecision(18, 2);

        builder.Property(x => x.SellingPrice)
               .HasPrecision(18, 2);

        builder.Property(x => x.OpeningStock)
               .HasPrecision(18, 3);

        builder.Property(x => x.ReorderLevel)
               .HasPrecision(18, 3);

        builder.Property(x => x.ImagePath)
       .HasMaxLength(500);
    }
}
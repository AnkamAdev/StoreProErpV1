using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StoreProERP.Data.Entities;

namespace StoreProERP.Data.Configurations;

public class SaleConfiguration : IEntityTypeConfiguration<Sale>
{
    public void Configure(EntityTypeBuilder<Sale> builder)
    {
        builder.HasKey(x => x.SaleId);

        builder.Property(x => x.SaleNo)
            .IsRequired()
            .HasMaxLength(30);

        builder.HasIndex(x => x.SaleNo)
            .IsUnique();

        builder.Property(x => x.InvoiceNo)
            .HasMaxLength(50);

        builder.Property(x => x.TotalAmount)
            .HasPrecision(18, 3)
            .HasDefaultValue(0);

        builder.Property(x => x.Remarks)
            .HasMaxLength(500);

        builder.Property(x => x.IsCancelled)
            .HasDefaultValue(false);

        builder.Property(x => x.SaleDate)
            .HasDefaultValueSql("GETDATE()");

        builder.HasOne(x => x.Customer)
            .WithMany()
            .HasForeignKey(x => x.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Details)
            .WithOne(x => x.Sale)
            .HasForeignKey(x => x.SaleId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
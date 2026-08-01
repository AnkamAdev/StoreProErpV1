using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StoreProERP.Data.Entities;

namespace StoreProERP.Data.Configurations;

public class PurchaseConfiguration : IEntityTypeConfiguration<Purchase>
{
    public void Configure(EntityTypeBuilder<Purchase> builder)
    {
        builder.HasKey(x => x.PurchaseId);

        builder.Property(x => x.PurchaseNo)
               .HasMaxLength(20)
               .IsRequired();

        builder.HasIndex(x => x.PurchaseNo)
               .IsUnique();

        builder.Property(x => x.InvoiceNo)
               .HasMaxLength(50);

        builder.Property(x => x.Remarks)
               .HasMaxLength(500);

        builder.Property(x => x.TotalAmount)
               .HasPrecision(18, 2);

        builder.Property(x => x.CreatedDate)
               .HasDefaultValueSql("GETDATE()");

        builder.Property(x => x.IsCancelled)
               .HasDefaultValue(false);

        builder.HasOne(x => x.Supplier)
               .WithMany(s => s.Purchases)
               .HasForeignKey(x => x.SupplierId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
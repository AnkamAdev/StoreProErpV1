using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StoreProERP.Data.Entities;

namespace StoreProERP.Data.Configurations;

public class PurchaseDetailConfiguration : IEntityTypeConfiguration<PurchaseDetail>
{
    public void Configure(EntityTypeBuilder<PurchaseDetail> builder)
    {
        builder.HasKey(x => x.PurchaseDetailId);

        builder.Property(x => x.Quantity)
               .HasPrecision(18, 3);

        builder.Property(x => x.PurchasePrice)
               .HasPrecision(18, 2);

        builder.Property(x => x.LineTotal)
               .HasPrecision(18, 2);

        builder.HasOne(x => x.Purchase)
               .WithMany(p => p.PurchaseDetails)
               .HasForeignKey(x => x.PurchaseId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Product)
               .WithMany()
               .HasForeignKey(x => x.ProductId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}

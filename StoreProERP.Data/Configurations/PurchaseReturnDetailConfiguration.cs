
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using StoreProERP.Data.Entities;

    namespace StoreProERP.Data.Configurations;

    public class PurchaseReturnDetailConfiguration
        : IEntityTypeConfiguration<PurchaseReturnDetail>
    {
        public void Configure(
            EntityTypeBuilder<PurchaseReturnDetail> builder)
        {
            builder.HasKey(x =>
                x.PurchaseReturnDetailId);

            builder.Property(x =>
                x.Quantity)
                .HasPrecision(18, 3);

            builder.Property(x =>
                x.PurchasePrice)
                .HasPrecision(18, 2);

            builder.Property(x =>
                x.LineTotal)
                .HasPrecision(18, 2);

            // Purchase return relationship
            builder.HasOne(x =>
                x.PurchaseReturn)
                .WithMany(x =>
                    x.Details)
                .HasForeignKey(x =>
                    x.PurchaseReturnId)
                .OnDelete(DeleteBehavior.Cascade);

            // Product relationship
            builder.HasOne(x =>
                x.Product)
                .WithMany()
                .HasForeignKey(x =>
                    x.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }


using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StoreProERP.Data.Entities;

namespace StoreProERP.Data.Configurations;

public class PurchaseReturnConfiguration
    : IEntityTypeConfiguration<PurchaseReturn>
{
    public void Configure(
        EntityTypeBuilder<PurchaseReturn> builder)
    {
        builder.HasKey(x =>
            x.PurchaseReturnId);

        builder.Property(x =>
            x.ReturnNo)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(x =>
            x.ReturnNo)
            .IsUnique();

        builder.Property(x =>
            x.ReturnDate)
            .IsRequired();

        builder.Property(x =>
            x.TotalAmount)
            .HasPrecision(18, 2);

        builder.Property(x =>
            x.Remarks)
            .HasMaxLength(500);

        // Purchase relationship
        builder.HasOne(x =>
            x.Purchase)
            .WithMany(x =>
                x.PurchaseReturns)
            .HasForeignKey(x =>
                x.PurchaseId)
            .OnDelete(DeleteBehavior.Restrict);

        // Supplier relationship
        builder.HasOne(x =>
            x.Supplier)
            .WithMany()
            .HasForeignKey(x =>
                x.SupplierId)
            .OnDelete(DeleteBehavior.Restrict);

        // Details
        builder.HasMany(x =>
            x.Details)
            .WithOne(x =>
                x.PurchaseReturn)
            .HasForeignKey(x =>
                x.PurchaseReturnId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
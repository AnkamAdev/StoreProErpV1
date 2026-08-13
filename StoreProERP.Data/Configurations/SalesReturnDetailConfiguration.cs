using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StoreProERP.Data.Entities;

namespace StoreProERP.Data.Configurations;

public class SalesReturnDetailConfiguration
    : IEntityTypeConfiguration<SalesReturnDetail>
{
    public void Configure(
        EntityTypeBuilder<SalesReturnDetail> builder)
    {
        builder.HasKey(x =>
            x.SalesReturnDetailId);

        builder.Property(x =>
                x.Quantity)
            .HasPrecision(18, 3);

        builder.Property(x =>
                x.SellingPrice)
            .HasPrecision(18, 2);

        builder.Property(x =>
                x.LineTotal)
            .HasPrecision(18, 2);

        // SalesReturn relationship
        builder.HasOne(x =>
                x.SalesReturn)
            .WithMany(x =>
                x.Details)
            .HasForeignKey(x =>
                x.SalesReturnId)
            .OnDelete(DeleteBehavior.Cascade);

        // Product relationship
        builder.HasOne(x =>
                x.Product)
            .WithMany()
            .HasForeignKey(x =>
                x.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        // Useful index for product-based return queries
        builder.HasIndex(x =>
            x.ProductId);
    }
}
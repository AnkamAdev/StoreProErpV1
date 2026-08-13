using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StoreProERP.Data.Entities;

namespace StoreProERP.Data.Configurations;

public class SalesReturnConfiguration
    : IEntityTypeConfiguration<SalesReturn>
{
    public void Configure(
        EntityTypeBuilder<SalesReturn> builder)
    {
        builder.HasKey(x =>
            x.SalesReturnId);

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

        // Sale relationship
        builder.HasOne(x =>
                x.Sale)
            .WithMany(x =>
                x.SalesReturns)
            .HasForeignKey(x =>
                x.SaleId)
            .OnDelete(DeleteBehavior.Restrict);

        // Customer relationship
        builder.HasOne(x =>
                x.Customer)
            .WithMany()
            .HasForeignKey(x =>
                x.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

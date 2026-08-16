using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoreProERP.Data.Configurations;


using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StoreProERP.Data.Entities;

public class StockMovementConfiguration
    : IEntityTypeConfiguration<StockMovement>
{
    public void Configure(
        EntityTypeBuilder<StockMovement> builder)
    {
        builder.HasKey(x =>
            x.StockMovementId);

        builder.Property(x =>
            x.MovementType)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(x =>
            x.ReferenceNo)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(x =>
            x.QuantityIn)
            .HasPrecision(18, 3);

        builder.Property(x =>
            x.QuantityOut)
            .HasPrecision(18, 3);

        builder.Property(x =>
            x.Balance)
            .HasPrecision(18, 3);

        builder.Property(x =>
            x.Remarks)
            .HasMaxLength(500);

        builder.Property(x =>
            x.MovementDate)
            .IsRequired();

        builder.Property(x =>
            x.CreatedDate)
            .HasDefaultValueSql("GETDATE()");

        builder.HasOne(x =>
            x.Product)
            .WithMany(x =>
                x.StockMovements)
            .HasForeignKey(x =>
                x.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x =>
            new
            {
                x.ProductId,
                x.MovementDate
            });

        builder.HasIndex(x =>
            x.ReferenceNo);
    }
}

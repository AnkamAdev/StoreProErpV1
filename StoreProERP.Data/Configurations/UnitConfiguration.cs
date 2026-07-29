using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StoreProERP.Data.Entities;

namespace StoreProERP.Data.Configurations;

public class UnitConfiguration : IEntityTypeConfiguration<Unit>
{
    public void Configure(EntityTypeBuilder<Unit> builder)
    {
        builder.HasKey(x => x.UnitId);

        builder.Property(x => x.UnitCode)
            .HasMaxLength(10)
            .IsRequired();

        builder.HasIndex(x => x.UnitCode)
            .IsUnique();

        builder.Property(x => x.UnitName)
            .HasMaxLength(50)
            .IsRequired();

        builder.HasIndex(x => x.UnitName)
            .IsUnique();

        builder.Property(x => x.ShortName)
            .HasMaxLength(10)
            .IsRequired();

        builder.Property(x => x.Description)
            .HasMaxLength(250);

        builder.Property(x => x.CreatedDate)
            .HasDefaultValueSql("GETDATE()");

        builder.Property(x => x.DecimalPlaces)
       .HasDefaultValue(2);
    }
}

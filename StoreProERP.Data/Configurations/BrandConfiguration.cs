using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StoreProERP.Data.Entities;

namespace StoreProERP.Data.Configurations;

public class BrandConfiguration : IEntityTypeConfiguration<Brand>
{
    public void Configure(EntityTypeBuilder<Brand> builder)
    {
        builder.HasKey(x => x.BrandId);

        builder.Property(x => x.BrandCode)
            .HasMaxLength(20)
            .IsRequired();

        builder.HasIndex(x => x.BrandCode)
            .IsUnique();

        builder.Property(x => x.BrandName)
            .HasMaxLength(100)
            .IsRequired();

        builder.HasIndex(x => x.BrandName)
            .IsUnique();

        builder.Property(x => x.Description)
            .HasMaxLength(250);

        builder.Property(x => x.CreatedDate)
            .HasDefaultValueSql("GETDATE()");
    }
}

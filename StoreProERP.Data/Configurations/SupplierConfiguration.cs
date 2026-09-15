using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StoreProERP.Data.Entities;

namespace StoreProERP.Data.Configurations;

public class SupplierConfiguration : IEntityTypeConfiguration<Supplier>
{
    public void Configure(EntityTypeBuilder<Supplier> builder)
    {
        builder.HasKey(x => x.SupplierId);

        builder.Property(x => x.SupplierCode)
            .HasMaxLength(20)
            .IsRequired();

        builder.HasIndex(x => x.SupplierCode)
            .IsUnique();

        builder.Property(x => x.SupplierName)
            .HasMaxLength(150)
            .IsRequired();

        builder.HasIndex(x => x.SupplierName);

        builder.Property(x => x.MobileNo)
            .HasMaxLength(20);

        builder.Property(x => x.Email)
            .HasMaxLength(150);

        builder.Property(x => x.TaxRegistrationNumber)
            .HasMaxLength(30);

        builder.Property(x => x.IdentityNumber)
            .HasMaxLength(30);

        builder.Property(x => x.PostalCode)
            .HasMaxLength(10);

        builder.Property(x => x.BankName)
            .HasMaxLength(100);

        builder.Property(x => x.AccountNumber)
            .HasMaxLength(30);

        builder.Property(x => x.IFSCCode)
            .HasMaxLength(20);

        builder.Property(x => x.CreatedDate)
            .HasDefaultValueSql("GETDATE()");

        builder.Property(x => x.CreditLimit)
       .HasPrecision(18, 2);

        builder.Property(x => x.OpeningBalance)
               .HasPrecision(18, 2);
    }
}
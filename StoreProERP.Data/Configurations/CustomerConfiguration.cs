using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StoreProERP.Data.Entities;

namespace StoreProERP.Data.Configurations;

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.HasKey(x => x.CustomerId);

        builder.HasIndex(x => x.CustomerCode).IsUnique();

        builder.Property(x => x.CustomerCode)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(x => x.CustomerName)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(x => x.MobileNo)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(x => x.ContactPerson)
            .HasMaxLength(100);

        builder.Property(x => x.AlternateMobileNo)
            .HasMaxLength(20);

        builder.Property(x => x.Email)
            .HasMaxLength(150);

        builder.Property(x => x.TaxRegistrationNumber)
            .HasMaxLength(20);

        builder.Property(x => x.AddressLine1)
            .HasMaxLength(250)
            .IsRequired();

        builder.Property(x => x.AddressLine2)
            .HasMaxLength(250);

        builder.Property(x => x.City)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.State)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.PostalCode)
            .HasMaxLength(20);

        builder.Property(x => x.ImagePath)
            .HasMaxLength(500);

        builder.Property(x => x.CreditLimit)
            .HasPrecision(18, 2);

        builder.Property(x => x.OpeningBalance)
            .HasPrecision(18, 2);
    }
}

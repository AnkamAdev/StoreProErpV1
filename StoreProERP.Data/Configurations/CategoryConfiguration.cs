using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StoreProERP.Data.Entities;

namespace StoreProERP.Data.Configurations;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.HasKey(x => x.CategoryId);

        builder.Property(x => x.CategoryName)
               .HasMaxLength(100)
               .IsRequired();

        builder.HasIndex(x => x.CategoryName)
               .IsUnique();

        builder.Property(x => x.Description)
               .HasMaxLength(500);

        builder.Property(x => x.CreatedDate)
               .HasDefaultValueSql("GETDATE()");
    }
}
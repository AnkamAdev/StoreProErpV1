using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StoreProERP.Data.Entities;

namespace StoreProERP.Data.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> entity)
    {
        entity.HasKey(e => e.UserId);

        entity.Property(e => e.UserName)
              .HasMaxLength(50)
              .IsRequired();

        entity.HasIndex(e => e.UserName)
              .IsUnique();

        entity.Property(e => e.PasswordHash)
              .HasMaxLength(500)
              .IsRequired();

        entity.Property(e => e.FullName)
              .HasMaxLength(100)
              .IsRequired();

        entity.Property(e => e.PasswordSalt)
              .HasMaxLength(200)
              .IsRequired();

        entity.Property(e => e.Email)
              .HasMaxLength(100);

        entity.Property(e => e.LastLoginDate);
    }

}
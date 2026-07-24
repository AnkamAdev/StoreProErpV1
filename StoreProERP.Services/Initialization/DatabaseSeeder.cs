using Microsoft.EntityFrameworkCore;
using StoreProERP.Data.Context;
using StoreProERP.Data.Entities;
using StoreProERP.Services.Interfaces;
using StoreProERP.Shared.Constants;
using StoreProERP.Shared.Utilities;

namespace StoreProERP.Services.Initialization;

public class DatabaseSeeder : IDatabaseSeeder
{
    private readonly ApplicationDbContext _context;

    public DatabaseSeeder(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task SeedAsync()
    {
        await _context.Database.MigrateAsync();

        if (await _context.Users.AnyAsync())
            return;

        var password = PasswordHasher.HashPassword("Admin@123");

        var admin = new User
        {
            UserName = ApplicationConstants.DefaultAdminUser,
            FullName = "System Administrator",
            PasswordHash = password.Hash,
            PasswordSalt = password.Salt,
            Email = "admin@storepro.local"
        };

        _context.Users.Add(admin);

        await _context.SaveChangesAsync();
    }
}
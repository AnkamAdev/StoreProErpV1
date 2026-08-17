using Microsoft.EntityFrameworkCore;
using StoreProERP.Data.Context;
using StoreProERP.Data.Entities;
using StoreProERP.Services.Interfaces;
using StoreProERP.Shared.Constants;
using StoreProERP.Shared.Utilities;

namespace StoreProERP.Services.Initialization;

public class DatabaseSeeder : IDatabaseSeeder
{
    private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

    public DatabaseSeeder(
        IDbContextFactory<ApplicationDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task SeedAsync()
    {
        await using var context =
            await _contextFactory
                .CreateDbContextAsync();

        if (await context.Users.AnyAsync())
            return;

        var password =
            PasswordHasher.HashPassword(
                "Admin@123");

        var admin = new User
        {
            UserName =
                ApplicationConstants
                    .DefaultAdminUser,

            FullName =
                "System Administrator",

            PasswordHash =
                password.Hash,

            PasswordSalt =
                password.Salt,

            Email =
                "admin@storepro.local"
        };

        context.Users.Add(admin);

        await context.SaveChangesAsync();
    }
}
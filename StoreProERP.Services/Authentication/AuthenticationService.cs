using Microsoft.EntityFrameworkCore;
using StoreProERP.Data.Context;
using StoreProERP.Services.Interfaces;
using StoreProERP.Services.Session;
using StoreProERP.Shared.Utilities;

namespace StoreProERP.Services.Authentication;

public class AuthenticationService : IAuthenticationService
{
    private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

            public AuthenticationService(
        IDbContextFactory<ApplicationDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<LoginResult> LoginAsync(string userName, string password)
    {
        await using var context =
        await _contextFactory.CreateDbContextAsync();

        var user = await context.Users
            .FirstOrDefaultAsync(x => x.UserName == userName && x.IsActive);

        if (user == null)
        {
            return new LoginResult
            {
                Success = false,
                Message = "Invalid user name or password."
            };
        }

        if (!PasswordHasher.VerifyPassword(
                password,
                user.PasswordHash,
                user.PasswordSalt))
        {
            return new LoginResult
            {
                Success = false,
                Message = "Invalid user name or password."
            };
        }

        user.LastLoginDate = DateTime.Now;

        await context.SaveChangesAsync();

        return new LoginResult
        {
            Success = true,

            Message = "Login Successful",

            Session = new UserSession
            {
                UserId = user.UserId,
                UserName = user.UserName,
                FullName = user.FullName
            }
        };
    }
}
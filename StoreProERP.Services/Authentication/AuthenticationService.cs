using Microsoft.EntityFrameworkCore;
using StoreProERP.Data.Context;
using StoreProERP.Services.Interfaces;
using StoreProERP.Services.Session;
using StoreProERP.Shared.Utilities;

namespace StoreProERP.Services.Authentication;

public class AuthenticationService : IAuthenticationService
{
    private readonly ApplicationDbContext _context;

    public AuthenticationService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<LoginResult> LoginAsync(string userName, string password)
    {
        var user = await _context.Users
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

        await _context.SaveChangesAsync();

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
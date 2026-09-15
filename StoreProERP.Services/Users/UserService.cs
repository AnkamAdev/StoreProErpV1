using Microsoft.EntityFrameworkCore;
using StoreProERP.Data.Context;
using StoreProERP.Data.Entities;
using StoreProERP.Services.Common;
using StoreProERP.Services.DTOs.Users;
using StoreProERP.Shared.Utilities;

namespace StoreProERP.Services.Users;

public class UserService : IUserService
{
    private readonly IDbContextFactory<ApplicationDbContext>
        _contextFactory;

    public UserService(
        IDbContextFactory<ApplicationDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<ServiceResult<List<UserDto>>> GetAllAsync()
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync();

        var users = await context.Users
            .AsNoTracking()
            .OrderBy(x => x.UserName)
            .Select(x => new UserDto
            {
                UserId = x.UserId,
                UserName = x.UserName,
                FullName = x.FullName,
                Email = x.Email,
                IsActive = x.IsActive,
                CreatedDate = x.CreatedDate,
                LastLoginDate = x.LastLoginDate
            })
            .ToListAsync();

        return ServiceResult<List<UserDto>>.Ok(users);
    }

    public async Task<ServiceResult<UserEditDto>>
        GetByIdAsync(int userId)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync();

        var user = await context.Users
            .AsNoTracking()
            .Where(x => x.UserId == userId)
            .Select(x => new UserEditDto
            {
                UserId = x.UserId,
                UserName = x.UserName,
                FullName = x.FullName,
                Email = x.Email,
                IsActive = x.IsActive
            })
            .FirstOrDefaultAsync();

        if (user == null)
            return ServiceResult<UserEditDto>
                .Fail("User not found.");

        return ServiceResult<UserEditDto>.Ok(user);
    }

    public async Task<bool> ExistsAsync(string userName)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync();

        string name = userName.Trim().ToUpper();

        return await context.Users
            .AnyAsync(x =>
                x.UserName.ToUpper() == name);
    }

    public async Task<bool> ExistsAsync(
        string userName,
        int excludeUserId)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync();

        string name = userName.Trim().ToUpper();

        return await context.Users
            .AnyAsync(x =>
                x.UserId != excludeUserId &&
                x.UserName.ToUpper() == name);
    }

    public async Task<ServiceResult> AddAsync(
        UserEditDto dto)
    {
        dto.UserName = dto.UserName.Trim();
        dto.FullName = dto.FullName.Trim();
        dto.Email = dto.Email?.Trim();

        if (await ExistsAsync(dto.UserName))
            return ServiceResult.Fail(
                "User name already exists.");

        if (string.IsNullOrWhiteSpace(dto.Password))
            return ServiceResult.Fail(
                "Password is required.");

        var (hash, salt) =
            PasswordHasher.HashPassword(dto.Password);

        await using var context =
            await _contextFactory.CreateDbContextAsync();

        var entity = new User
        {
            UserName = dto.UserName,
            FullName = dto.FullName,
            Email = string.IsNullOrWhiteSpace(dto.Email)
                ? null
                : dto.Email,

            PasswordHash = hash,
            PasswordSalt = salt,

            IsActive = dto.IsActive,
            CreatedDate = DateTime.Now
        };

        context.Users.Add(entity);

        await context.SaveChangesAsync();

        return ServiceResult.Ok(
            "User created successfully.");
    }

    public async Task<ServiceResult> UpdateAsync(
        UserEditDto dto)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync();

        var entity =
            await context.Users.FindAsync(dto.UserId);

        if (entity == null)
            return ServiceResult.Fail("User not found.");

        dto.UserName = dto.UserName.Trim();
        dto.FullName = dto.FullName.Trim();
        dto.Email = dto.Email?.Trim();

        if (await ExistsAsync(
                dto.UserName,
                dto.UserId))
        {
            return ServiceResult.Fail(
                "Another user with the same user name already exists.");
        }

        entity.UserName = dto.UserName;
        entity.FullName = dto.FullName;

        entity.Email =
            string.IsNullOrWhiteSpace(dto.Email)
                ? null
                : dto.Email;

        entity.IsActive = dto.IsActive;
        entity.ModifiedDate = DateTime.Now;

        // Blank password means keep existing password.
        if (!string.IsNullOrWhiteSpace(dto.Password))
        {
            var (hash, salt) =
                PasswordHasher.HashPassword(dto.Password);

            entity.PasswordHash = hash;
            entity.PasswordSalt = salt;
        }

        await context.SaveChangesAsync();

        return ServiceResult.Ok(
            "User updated successfully.");
    }

    public async Task<ServiceResult> DeactivateAsync(
        int userId)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync();

        var entity =
            await context.Users.FindAsync(userId);

        if (entity == null)
            return ServiceResult.Fail("User not found.");

        if (!entity.IsActive)
            return ServiceResult.Fail(
                "User is already inactive.");

        entity.IsActive = false;
        entity.ModifiedDate = DateTime.Now;

        await context.SaveChangesAsync();

        return ServiceResult.Ok(
            "User deactivated successfully.");
    }
}
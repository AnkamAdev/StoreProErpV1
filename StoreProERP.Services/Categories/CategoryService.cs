using Microsoft.EntityFrameworkCore;
using StoreProERP.Data.Context;
using StoreProERP.Data.Entities;
using StoreProERP.Services.Common;
using StoreProERP.Services.DTOs.Categories;

namespace StoreProERP.Services.Categories;

public class CategoryService : ICategoryService
{
    private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

    public CategoryService(
        IDbContextFactory<ApplicationDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<ServiceResult<List<CategoryDto>>> GetAllAsync()
    {
        await using var context =
    await _contextFactory.CreateDbContextAsync();

        var categories = await context.Categories
            .AsNoTracking()
            .OrderBy(c => c.CategoryName)
            .Select(c => new CategoryDto
            {
                CategoryId = c.CategoryId,
                CategoryName = c.CategoryName,
                Description = c.Description,
                IsActive = c.IsActive
            })
            .ToListAsync();

        return ServiceResult<List<CategoryDto>>.Ok(categories);
    }

    public async Task<ServiceResult<CategoryDto>> GetByIdAsync(int id)
    {
        await using var context =
    await _contextFactory.CreateDbContextAsync();

        var category = await context.Categories
            .AsNoTracking()
            .Where(c => c.CategoryId == id)
            .Select(c => new CategoryDto
            {
                CategoryId = c.CategoryId,
                CategoryName = c.CategoryName,
                Description = c.Description,
                IsActive = c.IsActive
            })
            .FirstOrDefaultAsync();

        if (category == null)
        {
            return ServiceResult<CategoryDto>.Fail("Category not found.");
        }

        return ServiceResult<CategoryDto>.Ok(category);
    }

    public async Task<bool> ExistsAsync(string categoryName)
    {
        await using var context =
    await _contextFactory.CreateDbContextAsync();

        string name = categoryName.Trim().ToUpper();

        return await context.Categories
            .AnyAsync(c => c.CategoryName.ToUpper() == name);
    }

    public async Task<bool> ExistsAsync(
    string categoryName,
    int excludeCategoryId)
    {
        await using var context =
    await _contextFactory.CreateDbContextAsync();

        string name = categoryName.Trim().ToUpper();

        return await context.Categories
            .AnyAsync(c =>
                c.CategoryId != excludeCategoryId &&
                c.CategoryName.ToUpper() == name);
    }
    public async Task<ServiceResult> AddAsync(CategoryDto dto)
    {
        await using var context =
    await _contextFactory.CreateDbContextAsync();

        dto.CategoryName = dto.CategoryName.Trim();
        dto.Description = dto.Description?.Trim();

        if (await ExistsAsync(dto.CategoryName))
        {
            return ServiceResult.Fail("Category already exists.");
        }

        var entity = new Category
        {
            CategoryName = dto.CategoryName.Trim(),
            Description = dto.Description?.Trim(),
            IsActive = dto.IsActive,
            CreatedDate = DateTime.Now
        };

        context.Categories.Add(entity);

        await context.SaveChangesAsync();

        return ServiceResult.Ok("Category added successfully.");
    }

    public async Task<ServiceResult> UpdateAsync(CategoryDto dto)
    {
        await using var context =
    await _contextFactory.CreateDbContextAsync();

        dto.CategoryName = dto.CategoryName.Trim();
        dto.Description = dto.Description?.Trim();
        var entity = await context.Categories
            .FindAsync(dto.CategoryId);

        if (await ExistsAsync(dto.CategoryName, dto.CategoryId))
        {
            return ServiceResult.Fail(
                "Another category with the same name already exists.");
        }

        bool duplicateExists = await context.Categories.AnyAsync(c =>
            c.CategoryId != dto.CategoryId &&
            c.CategoryName == dto.CategoryName.Trim());

        if (duplicateExists)
        {
            return ServiceResult.Fail("Another category with the same name already exists.");
        }

        entity.CategoryName = dto.CategoryName.Trim();
        entity.Description = dto.Description;
        entity.IsActive = dto.IsActive;
        entity.ModifiedDate = DateTime.Now;

        await context.SaveChangesAsync();

        return ServiceResult.Ok("Category updated successfully.");
    }

    public async Task<ServiceResult> DeleteAsync(int id)
    {
        await using var context =
    await _contextFactory.CreateDbContextAsync();

        var entity = await context.Categories.FindAsync(id);

        if (entity == null)
        {
            return ServiceResult.Fail("Category not found.");
        }

        // Future enhancement:
        // Check if products exist before allowing deletion.

        context.Categories.Remove(entity);

        await context.SaveChangesAsync();

        return ServiceResult.Ok("Category deleted successfully.");
    }

    public async Task<List<LookupDto>> GetLookupAsync()
    {
        await using var context =
    await _contextFactory.CreateDbContextAsync();

        return await context.Categories
            .AsNoTracking()
            .Where(c => c.IsActive)
            .OrderBy(c => c.CategoryName)
            .Select(c => new LookupDto
            {
                Id = c.CategoryId,
                Name = c.CategoryName
            })
            .ToListAsync();
    }

    public async Task<ServiceResult> DeactivateAsync(int categoryId)
    {
        await using var context =
    await _contextFactory.CreateDbContextAsync();

        var category = await context.Categories
            .FindAsync(categoryId);

        if (category == null)
        {
            return ServiceResult.Fail("Category not found.");
        }

        if (!category.IsActive)
        {
            return ServiceResult.Fail("Category is already inactive.");
        }

        category.IsActive = false;
        category.ModifiedDate = DateTime.Now;

        await context.SaveChangesAsync();

        return ServiceResult.Ok("Category deactivated successfully.");
    }


}
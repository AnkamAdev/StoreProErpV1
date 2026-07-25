using Microsoft.EntityFrameworkCore;
using StoreProERP.Data.Context;
using StoreProERP.Data.Entities;
using StoreProERP.Services.Common;
using StoreProERP.Services.DTOs.Categories;

namespace StoreProERP.Services.Categories;

public class CategoryService : ICategoryService
{
    private readonly ApplicationDbContext _context;

    public CategoryService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ServiceResult<List<CategoryDto>>> GetAllAsync()
    {
        var categories = await _context.Categories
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
        var category = await _context.Categories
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
        return await _context.Categories
            .AnyAsync(c => c.CategoryName == categoryName.Trim());
    }

    public async Task<ServiceResult> AddAsync(CategoryDto dto)
    {
        if (await ExistsAsync(dto.CategoryName))
        {
            return ServiceResult.Fail("Category already exists.");
        }

        var entity = new Category
        {
            CategoryName = dto.CategoryName.Trim(),
            Description = dto.Description,
            IsActive = dto.IsActive,
            CreatedDate = DateTime.Now
        };

        _context.Categories.Add(entity);

        await _context.SaveChangesAsync();

        return ServiceResult.Ok("Category added successfully.");
    }

    public async Task<ServiceResult> UpdateAsync(CategoryDto dto)
    {
        var entity = await _context.Categories
            .FindAsync(dto.CategoryId);

        if (entity == null)
        {
            return ServiceResult.Fail("Category not found.");
        }

        bool duplicateExists = await _context.Categories.AnyAsync(c =>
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

        await _context.SaveChangesAsync();

        return ServiceResult.Ok("Category updated successfully.");
    }

    public async Task<ServiceResult> DeleteAsync(int id)
    {
        var entity = await _context.Categories.FindAsync(id);

        if (entity == null)
        {
            return ServiceResult.Fail("Category not found.");
        }

        // Future enhancement:
        // Check if products exist before allowing deletion.

        _context.Categories.Remove(entity);

        await _context.SaveChangesAsync();

        return ServiceResult.Ok("Category deleted successfully.");
    }

    public async Task<List<LookupDto>> GetLookupAsync()
    {
        return await _context.Categories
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
}
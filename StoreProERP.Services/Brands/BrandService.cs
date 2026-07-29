using Microsoft.EntityFrameworkCore;
using StoreProERP.Data.Context;
using StoreProERP.Data.Entities;
using StoreProERP.Services.Brands;
using StoreProERP.Services.Common;
using StoreProERP.Services.DTOs;

namespace StoreProERP.Services.Implementations;

public class BrandService : IBrandService
{
    private readonly ApplicationDbContext _context;

    public BrandService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ServiceResult<string>> GenerateBrandCodeAsync()
    {
        var lastCode = await _context.Brands
            .OrderByDescending(x => x.BrandId)
            .Select(x => x.BrandCode)
            .FirstOrDefaultAsync();

        int next = 1;

        if (!string.IsNullOrWhiteSpace(lastCode) &&
            lastCode.Length > 3 &&
            int.TryParse(lastCode.Substring(3), out int number))
        {
            next = number + 1;
        }

        return ServiceResult<string>.Ok($"BRD{next:D4}");
    }

    public async Task<ServiceResult<List<BrandDto>>> GetAllAsync()
    {
        var brands = await _context.Brands
            .OrderBy(x => x.BrandName)
            .Select(x => new BrandDto
            {
                BrandId = x.BrandId,
                BrandCode = x.BrandCode,
                BrandName = x.BrandName,
                Description = x.Description,
                IsActive = x.IsActive
            })
            .ToListAsync();

        return ServiceResult<List<BrandDto>>.Ok(brands);
    }

    public async Task<ServiceResult<BrandDto>> GetByIdAsync(int brandId)
    {
        var brand = await _context.Brands
            .Where(x => x.BrandId == brandId)
            .Select(x => new BrandDto
            {
                BrandId = x.BrandId,
                BrandCode = x.BrandCode,
                BrandName = x.BrandName,
                Description = x.Description,
                IsActive = x.IsActive
            })
            .FirstOrDefaultAsync();

        if (brand == null)
            return ServiceResult<BrandDto>.Fail("Brand not found.");

        return ServiceResult<BrandDto>.Ok(brand);
    }

    public async Task<ServiceResult> AddAsync(BrandDto dto)
    {
        bool codeExists = await _context.Brands
            .AnyAsync(x => x.BrandCode == dto.BrandCode);

        if (codeExists)
            return ServiceResult.Fail("Brand Code already exists.");

        bool nameExists = await _context.Brands
            .AnyAsync(x => x.BrandName == dto.BrandName);

        if (nameExists)
            return ServiceResult.Fail("Brand Name already exists.");

        var brand = new Brand
        {
            BrandCode = dto.BrandCode,
            BrandName = dto.BrandName,
            Description = dto.Description,
            IsActive = dto.IsActive
        };

        _context.Brands.Add(brand);

        await _context.SaveChangesAsync();

        return ServiceResult.Ok("Brand saved successfully.");
    }

    public async Task<ServiceResult> UpdateAsync(BrandDto dto)
    {
        var brand = await _context.Brands
            .FirstOrDefaultAsync(x => x.BrandId == dto.BrandId);

        if (brand == null)
            return ServiceResult.Fail("Brand not found.");

        bool nameExists = await _context.Brands
            .AnyAsync(x => x.BrandId != dto.BrandId &&
                           x.BrandName == dto.BrandName);

        if (nameExists)
            return ServiceResult.Fail("Brand Name already exists.");

        brand.BrandName = dto.BrandName;
        brand.Description = dto.Description;
        brand.IsActive = dto.IsActive;

        await _context.SaveChangesAsync();

        return ServiceResult.Ok("Brand updated successfully.");
    }

    public async Task<ServiceResult> DeactivateAsync(int brandId)
    {
        var brand = await _context.Brands
            .FirstOrDefaultAsync(x => x.BrandId == brandId);

        if (brand == null)
            return ServiceResult.Fail("Brand not found.");

        brand.IsActive = false;

        await _context.SaveChangesAsync();

        return ServiceResult.Ok("Brand deactivated successfully.");
    }

}

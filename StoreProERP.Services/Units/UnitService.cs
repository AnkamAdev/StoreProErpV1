using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using StoreProERP.Data.Context;
using StoreProERP.Data.Entities;
using StoreProERP.Services.Common;
using StoreProERP.Services.DTOs;
using StoreProERP.Services.Interfaces;

namespace StoreProERP.Services.Implementations;

public class UnitService : IUnitService
{
    private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

    public UnitService(
        IDbContextFactory<ApplicationDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<ServiceResult<string>> GenerateUnitCodeAsync()
    {
        await using var context =
    await _contextFactory.CreateDbContextAsync();

        var lastCode = await context.Units
            .OrderByDescending(x => x.UnitId)
            .Select(x => x.UnitCode)
            .FirstOrDefaultAsync();

        int next = 1;

        if (!string.IsNullOrWhiteSpace(lastCode) &&
            lastCode.Length > 3 &&
            int.TryParse(lastCode.Substring(3), out int number))
        {
            next = number + 1;
        }

        return ServiceResult<string>.Ok($"UNT{next:D4}");
    }

    public async Task<ServiceResult<List<UnitDto>>> GetAllAsync()
    {
        await using var context =
    await _contextFactory.CreateDbContextAsync();

        var units = await context.Units
            .OrderBy(x => x.UnitName)
            .Select(x => new UnitDto
            {
                UnitId = x.UnitId,
                UnitCode = x.UnitCode,
                UnitName = x.UnitName,
                ShortName = x.ShortName,
                Description = x.Description,
                DecimalPlaces = x.DecimalPlaces,
                IsActive = x.IsActive
            })
            .ToListAsync();

        return ServiceResult<List<UnitDto>>.Ok(units);
    }

    public async Task<ServiceResult<UnitDto>> GetByIdAsync(int unitId)
    {
        await using var context =
    await _contextFactory.CreateDbContextAsync();

        var unit = await context.Units
            .Where(x => x.UnitId == unitId)
            .Select(x => new UnitDto
            {
                UnitId = x.UnitId,
                UnitCode = x.UnitCode,
                UnitName = x.UnitName,
                ShortName = x.ShortName,
                Description = x.Description,
                DecimalPlaces = x.DecimalPlaces,
                IsActive = x.IsActive
            })
            .FirstOrDefaultAsync();

        if (unit == null)
            return ServiceResult<UnitDto>.Fail("Unit not found.");

        return ServiceResult<UnitDto>.Ok(unit);
    }

    public async Task<ServiceResult> AddAsync(UnitDto dto)
    {
        await using var context =
    await _contextFactory.CreateDbContextAsync();

        bool exists = await context.Units
            .AnyAsync(x => x.UnitCode == dto.UnitCode);

        if (exists)
            return ServiceResult.Fail("Unit Code already exists.");

        var unit = new Unit
        {
            UnitCode = dto.UnitCode,
            UnitName = dto.UnitName,
            ShortName = dto.ShortName,
            Description = dto.Description,
            DecimalPlaces = dto.DecimalPlaces,
            IsActive = dto.IsActive
        };

        context.Units.Add(unit);

        await context.SaveChangesAsync();

        return ServiceResult.Ok("Unit saved successfully.");
    }
    public async Task<ServiceResult> UpdateAsync(UnitDto dto)
    {
        await using var context =
    await _contextFactory.CreateDbContextAsync();

        var unit = await context.Units
            .FirstOrDefaultAsync(x => x.UnitId == dto.UnitId);

        if (unit == null)
            return ServiceResult.Fail("Unit not found.");

        unit.UnitName = dto.UnitName;
        unit.ShortName = dto.ShortName;
        unit.Description = dto.Description;
        unit.DecimalPlaces = dto.DecimalPlaces;
        unit.IsActive = dto.IsActive;

        await context.SaveChangesAsync();

        return ServiceResult.Ok("Unit updated successfully.");
    }

    public async Task<ServiceResult> DeactivateAsync(int unitId)
    {
        await using var context =
    await _contextFactory.CreateDbContextAsync();

        var unit = await context.Units
            .FirstOrDefaultAsync(x => x.UnitId == unitId);

        if (unit == null)
            return ServiceResult.Fail("Unit not found.");

        unit.IsActive = false;

        await context.SaveChangesAsync();

        return ServiceResult.Ok("Unit deactivated successfully.");
    }
}

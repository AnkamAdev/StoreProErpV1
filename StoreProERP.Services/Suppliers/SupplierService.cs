using Microsoft.EntityFrameworkCore;
using StoreProERP.Data.Context;
using StoreProERP.Data.Entities;
using StoreProERP.Services.Common;
using StoreProERP.Services.DTOs;
using StoreProERP.Services.Interfaces;

namespace StoreProERP.Services.Implementations;

public class SupplierService : ISupplierService
{
    private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

    public SupplierService(
        IDbContextFactory<ApplicationDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<ServiceResult<string>> GenerateSupplierCodeAsync()
    {
        await using var context =
    await _contextFactory.CreateDbContextAsync();

        var lastCode = await context.Suppliers
            .OrderByDescending(x => x.SupplierId)
            .Select(x => x.SupplierCode)
            .FirstOrDefaultAsync();

        int nextNumber = 1;

        if (!string.IsNullOrWhiteSpace(lastCode) &&
            lastCode.Length > 3 &&
            int.TryParse(lastCode.Substring(3), out int number))
        {
            nextNumber = number + 1;
        }

        string code = $"SUP{nextNumber:D6}";

        return ServiceResult<string>.Ok(code);
    }

    public async Task<ServiceResult<List<SupplierDto>>> GetAllAsync()
    {

        await using var context =
    await _contextFactory.CreateDbContextAsync();

        var suppliers = await context.Suppliers
            .OrderBy(x => x.SupplierName)
            .Select(x => new SupplierDto
            {
                SupplierId = x.SupplierId,
                SupplierCode = x.SupplierCode,
                SupplierName = x.SupplierName,
                ContactPerson = x.ContactPerson,
                MobileNo = x.MobileNo,
                AlternateMobileNo = x.AlternateMobileNo,
                Email = x.Email,
                TaxRegistrationNumber = x.TaxRegistrationNumber,
                IdentityNumber = x.IdentityNumber,
                AddressLine1 = x.AddressLine1,
                AddressLine2 = x.AddressLine2,
                City = x.City,
                State = x.State,
                PostalCode = x.PostalCode,
                CreditLimit = x.CreditLimit,
                OpeningBalance = x.OpeningBalance,
                BankName = x.BankName,
                AccountNumber = x.AccountNumber,
                IFSCCode = x.IFSCCode,
                ImagePath = x.ImagePath,
                IsActive = x.IsActive
            })
            .ToListAsync();

        return ServiceResult<List<SupplierDto>>.Ok(suppliers);
    }

    public async Task<ServiceResult<SupplierDto>> GetByIdAsync(int supplierId)
    {

        await using var context =
    await _contextFactory.CreateDbContextAsync();

        var supplier = await context.Suppliers
            .Where(x => x.SupplierId == supplierId)
            .Select(x => new SupplierDto
            {
                SupplierId = x.SupplierId,
                SupplierCode = x.SupplierCode,
                SupplierName = x.SupplierName,
                ContactPerson = x.ContactPerson,
                MobileNo = x.MobileNo,
                AlternateMobileNo = x.AlternateMobileNo,
                Email = x.Email,
                TaxRegistrationNumber = x.TaxRegistrationNumber,
                IdentityNumber = x.IdentityNumber,
                AddressLine1 = x.AddressLine1,
                AddressLine2 = x.AddressLine2,
                City = x.City,
                State = x.State,
                PostalCode = x.PostalCode,
                CreditLimit = x.CreditLimit,
                OpeningBalance = x.OpeningBalance,
                BankName = x.BankName,
                AccountNumber = x.AccountNumber,
                IFSCCode = x.IFSCCode,
                ImagePath = x.ImagePath,
                IsActive = x.IsActive
            })
            .FirstOrDefaultAsync();

        if (supplier == null)
            return ServiceResult<SupplierDto>.Fail("Supplier not found.");

        return ServiceResult<SupplierDto>.Ok(supplier);
    }

    public async Task<ServiceResult> AddAsync(SupplierDto dto)
    {
        await using var context =
    await _contextFactory.CreateDbContextAsync();

        bool exists = await context.Suppliers
            .AnyAsync(x => x.SupplierCode == dto.SupplierCode);

        if (exists)
            return ServiceResult.Fail("Supplier code already exists.");

        var supplier = new Supplier
        {
            SupplierCode = dto.SupplierCode,
            SupplierName = dto.SupplierName,
            ContactPerson = dto.ContactPerson,
            MobileNo = dto.MobileNo,
            AlternateMobileNo = dto.AlternateMobileNo,
            Email = dto.Email,
            TaxRegistrationNumber = dto.TaxRegistrationNumber,
            IdentityNumber = dto.IdentityNumber,
            AddressLine1 = dto.AddressLine1,
            AddressLine2 = dto.AddressLine2,
            City = dto.City,
            State = dto.State,
            PostalCode = dto.PostalCode,
            CreditLimit = dto.CreditLimit,
            OpeningBalance = dto.OpeningBalance,
            BankName = dto.BankName,
            AccountNumber = dto.AccountNumber,
            IFSCCode = dto.IFSCCode,
            ImagePath = dto.ImagePath,
            IsActive = dto.IsActive
        };

        context.Suppliers.Add(supplier);

        await context.SaveChangesAsync();

        return ServiceResult.Ok("Supplier saved successfully.");
    }

    public async Task<ServiceResult> UpdateAsync(SupplierDto dto)
    {
        await using var context =
    await _contextFactory.CreateDbContextAsync();

        var supplier = await context.Suppliers
            .FirstOrDefaultAsync(x => x.SupplierId == dto.SupplierId);

        if (supplier == null)
            return ServiceResult.Fail("Supplier not found.");

        supplier.SupplierName = dto.SupplierName;
        supplier.ContactPerson = dto.ContactPerson;
        supplier.MobileNo = dto.MobileNo;
        supplier.AlternateMobileNo = dto.AlternateMobileNo;
        supplier.Email = dto.Email;
        supplier.TaxRegistrationNumber = dto.TaxRegistrationNumber;
        supplier.IdentityNumber = dto.IdentityNumber;
        supplier.AddressLine1 = dto.AddressLine1;
        supplier.AddressLine2 = dto.AddressLine2;
        supplier.City = dto.City;
        supplier.State = dto.State;
        supplier.PostalCode = dto.PostalCode;
        supplier.CreditLimit = dto.CreditLimit;
        supplier.OpeningBalance = dto.OpeningBalance;
        supplier.BankName = dto.BankName;
        supplier.AccountNumber = dto.AccountNumber;
        supplier.IFSCCode = dto.IFSCCode;
        supplier.ImagePath = dto.ImagePath;
        supplier.IsActive = dto.IsActive;

        await context.SaveChangesAsync();

        return ServiceResult.Ok("Supplier updated successfully.");
    }

    public async Task<ServiceResult> DeactivateAsync(int supplierId)
    {
        await using var context =
    await _contextFactory.CreateDbContextAsync();

        var supplier = await context.Suppliers
            .FirstOrDefaultAsync(x => x.SupplierId == supplierId);

        if (supplier == null)
            return ServiceResult.Fail("Supplier not found.");

        supplier.IsActive = false;

        await context.SaveChangesAsync();

        return ServiceResult.Ok("Supplier deactivated successfully.");
    }

    public async Task<ServiceResult<List<SupplierDto>>> GetActiveAsync()
    {
        await using var context =
    await _contextFactory.CreateDbContextAsync();

        var suppliers = await context.Suppliers
            .Where(x => x.IsActive)
            .OrderBy(x => x.SupplierName)
            .Select(x => new SupplierDto
            {
                SupplierId = x.SupplierId,
                SupplierCode = x.SupplierCode,
                SupplierName = x.SupplierName,
                ContactPerson = x.ContactPerson,
                MobileNo = x.MobileNo,
                Email = x.Email,
                AddressLine1 = x.AddressLine1,
                CreditLimit = x.CreditLimit,
                IsActive = x.IsActive
            })
            .ToListAsync();

        return ServiceResult<List<SupplierDto>>.Ok(suppliers);
    }
}
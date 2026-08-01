using Microsoft.EntityFrameworkCore;
using StoreProERP.Data.Context;
using StoreProERP.Data.Entities;
using StoreProERP.Services.Common;
using StoreProERP.Services.DTOs;
using StoreProERP.Services.Interfaces;

namespace StoreProERP.Services.Implementations;

public class SupplierService : ISupplierService
{
    private readonly ApplicationDbContext _context;

    public SupplierService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ServiceResult<string>> GenerateSupplierCodeAsync()
    {
        var lastCode = await _context.Suppliers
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
        var suppliers = await _context.Suppliers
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
                GSTIN = x.GSTIN,
                PAN = x.PAN,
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
        var supplier = await _context.Suppliers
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
                GSTIN = x.GSTIN,
                PAN = x.PAN,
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
        bool exists = await _context.Suppliers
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
            GSTIN = dto.GSTIN,
            PAN = dto.PAN,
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

        _context.Suppliers.Add(supplier);

        await _context.SaveChangesAsync();

        return ServiceResult.Ok("Supplier saved successfully.");
    }

    public async Task<ServiceResult> UpdateAsync(SupplierDto dto)
    {
        var supplier = await _context.Suppliers
            .FirstOrDefaultAsync(x => x.SupplierId == dto.SupplierId);

        if (supplier == null)
            return ServiceResult.Fail("Supplier not found.");

        supplier.SupplierName = dto.SupplierName;
        supplier.ContactPerson = dto.ContactPerson;
        supplier.MobileNo = dto.MobileNo;
        supplier.AlternateMobileNo = dto.AlternateMobileNo;
        supplier.Email = dto.Email;
        supplier.GSTIN = dto.GSTIN;
        supplier.PAN = dto.PAN;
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

        await _context.SaveChangesAsync();

        return ServiceResult.Ok("Supplier updated successfully.");
    }

    public async Task<ServiceResult> DeactivateAsync(int supplierId)
    {
        var supplier = await _context.Suppliers
            .FirstOrDefaultAsync(x => x.SupplierId == supplierId);

        if (supplier == null)
            return ServiceResult.Fail("Supplier not found.");

        supplier.IsActive = false;

        await _context.SaveChangesAsync();

        return ServiceResult.Ok("Supplier deactivated successfully.");
    }

    public async Task<ServiceResult<List<SupplierDto>>> GetActiveAsync()
    {
        var suppliers = await _context.Suppliers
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
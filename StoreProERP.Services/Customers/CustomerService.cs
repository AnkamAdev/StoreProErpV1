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

namespace StoreProERP.Services.Customers;

public class CustomerService : ICustomerService
{
    private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

    public CustomerService(
        IDbContextFactory<ApplicationDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<bool> ExistsCodeAsync(string customerCode)
    {
        await using var context = await CreateContextAsync();
        return await context.Customers
            .AnyAsync(c => c.CustomerCode == customerCode);
    }

    public async Task<bool> ExistsCodeAsync(
        string customerCode,
        int excludeCustomerId)
    {
        await using var context = await CreateContextAsync();
        return await context.Customers
            .AnyAsync(c =>
                c.CustomerCode == customerCode &&
                c.CustomerId != excludeCustomerId);
    }

    // Methods will be implemented one by one.

    private async Task<string> GenerateCustomerCodeAsync()
    {
        await using var context = await CreateContextAsync();
        const string prefix = "CUS";

        var lastCode = await context.Customers
            .AsNoTracking()
            .Where(c => c.CustomerCode.StartsWith(prefix))
            .OrderByDescending(c => c.CustomerCode)
            .Select(c => c.CustomerCode)
            .FirstOrDefaultAsync();

        if (string.IsNullOrWhiteSpace(lastCode))
            return $"{prefix}000001";

        string numberPart = lastCode.Substring(prefix.Length);

        if (!int.TryParse(numberPart, out int number))
            return $"{prefix}000001";

        return $"{prefix}{number + 1:D6}";
    }

    public async Task<string> GetNextCustomerCodeAsync()
    {
        return await GenerateCustomerCodeAsync();
    }

    public async Task<List<LookupDto>> GetLookupAsync()
    {
        await using var context = await CreateContextAsync();
        return await context.Customers
            .AsNoTracking()
            .Where(c => c.IsActive)
            .OrderBy(c => c.CustomerName)
            .Select(c => new LookupDto
            {
                Id = c.CustomerId,
                Name = c.CustomerName
            })
            .ToListAsync();
    }

    public async Task<ServiceResult<List<CustomerDto>>> GetAllAsync()
    {
        await using var context = await CreateContextAsync();
        var customers = await context.Customers
            .AsNoTracking()
            .OrderBy(c => c.CustomerName)
            .Select(c => new CustomerDto
            {
                CustomerId = c.CustomerId,
                CustomerCode = c.CustomerCode,
                CustomerName = c.CustomerName,
                ContactPerson = c.ContactPerson,
                MobileNo = c.MobileNo,
                AlternateMobileNo = c.AlternateMobileNo,
                Email = c.Email,
                TaxRegistrationNumber = c.TaxRegistrationNumber,
                AddressLine1 = c.AddressLine1,
                AddressLine2 = c.AddressLine2,
                City = c.City,
                State = c.State,
                PostalCode = c.PostalCode,
                CreditLimit = c.CreditLimit,
                OpeningBalance = c.OpeningBalance,
                ImagePath = c.ImagePath,
                IsActive = c.IsActive
            })
            .ToListAsync();

        return ServiceResult<List<CustomerDto>>.Ok(customers);
    }

    public async Task<ServiceResult<CustomerDto>> GetByIdAsync(int customerId)
    {
        await using var context = await CreateContextAsync();
        var customer = await context.Customers
            .AsNoTracking()
            .Where(c => c.CustomerId == customerId)
            .Select(c => new CustomerDto
            {
                CustomerId = c.CustomerId,
                CustomerCode = c.CustomerCode,
                CustomerName = c.CustomerName,
                ContactPerson = c.ContactPerson,
                MobileNo = c.MobileNo,
                AlternateMobileNo = c.AlternateMobileNo,
                Email = c.Email,
                TaxRegistrationNumber = c.TaxRegistrationNumber,
                AddressLine1 = c.AddressLine1,
                AddressLine2 = c.AddressLine2,
                City = c.City,
                State = c.State,
                PostalCode = c.PostalCode,
                CreditLimit = c.CreditLimit,
                OpeningBalance = c.OpeningBalance,
                ImagePath = c.ImagePath,
                IsActive = c.IsActive
            })
            .FirstOrDefaultAsync();

        if (customer == null)
            return ServiceResult<CustomerDto>.Fail("Customer not found.");

        return ServiceResult<CustomerDto>.Ok(customer);
    }

    public async Task<ServiceResult> AddAsync(CustomerDto dto)
    {
        try
        {
            await using var context = await CreateContextAsync(); 

            if (await ExistsCodeAsync(dto.CustomerCode))
                return ServiceResult.Fail("Customer code already exists.");

            var customer = new Customer
            {
                CustomerCode = dto.CustomerCode.Trim(),
                CustomerName = dto.CustomerName.Trim(),
                ContactPerson = dto.ContactPerson?.Trim(),
                MobileNo = dto.MobileNo.Trim(),
                AlternateMobileNo = dto.AlternateMobileNo?.Trim(),
                Email = dto.Email?.Trim(),
                TaxRegistrationNumber = dto.TaxRegistrationNumber?.Trim(),
                AddressLine1 = dto.AddressLine1.Trim(),
                AddressLine2 = dto.AddressLine2?.Trim(),
                City = dto.City.Trim(),
                State = dto.State.Trim(),
                PostalCode = dto.PostalCode?.Trim(),
                CreditLimit = dto.CreditLimit,
                OpeningBalance = dto.OpeningBalance,
                ImagePath = dto.ImagePath,
                IsActive = dto.IsActive,
                CreatedDate = DateTime.Now
            };

            context.Customers.Add(customer);

            await context.SaveChangesAsync();

            return ServiceResult.Ok("Customer saved successfully.");
        }
        catch (Exception ex)
        {
            return ServiceResult.Fail(ex.Message);
        }
    }

    public async Task<ServiceResult> UpdateAsync(CustomerDto dto)
    {
        await using var context = await CreateContextAsync();
        var customer = await context.Customers
            .FirstOrDefaultAsync(c => c.CustomerId == dto.CustomerId);

        if (customer == null)
            return ServiceResult.Fail("Customer not found.");

        if (await ExistsCodeAsync(dto.CustomerCode, dto.CustomerId))
            return ServiceResult.Fail("Another customer already uses this code.");

        customer.CustomerName = dto.CustomerName.Trim();
        customer.ContactPerson = dto.ContactPerson?.Trim();
        customer.MobileNo = dto.MobileNo.Trim();
        customer.AlternateMobileNo = dto.AlternateMobileNo?.Trim();
        customer.Email = dto.Email?.Trim();
        customer.TaxRegistrationNumber = dto.TaxRegistrationNumber?.Trim();
        customer.AddressLine1 = dto.AddressLine1.Trim();
        customer.AddressLine2 = dto.AddressLine2?.Trim();
        customer.City = dto.City.Trim();
        customer.State = dto.State.Trim();
        customer.PostalCode = dto.PostalCode?.Trim();
        customer.CreditLimit = dto.CreditLimit;
        customer.OpeningBalance = dto.OpeningBalance;
        customer.ImagePath = dto.ImagePath;
        customer.IsActive = dto.IsActive;
        customer.ModifiedDate = DateTime.Now;

        await context.SaveChangesAsync();

        return ServiceResult.Ok("Customer updated successfully.");
    }

    public async Task<ServiceResult> DeactivateAsync(int customerId)
    {

        await using var context = await CreateContextAsync();
        var customer = await context.Customers
            .FirstOrDefaultAsync(c => c.CustomerId == customerId);

        if (customer == null)
            return ServiceResult.Fail("Customer not found.");

        if (!customer.IsActive)
            return ServiceResult.Fail("Customer is already inactive.");

        customer.IsActive = false;
        customer.ModifiedDate = DateTime.Now;

        await context.SaveChangesAsync();

        return ServiceResult.Ok("Customer deactivated successfully.");
    }

    public async Task<ServiceResult<List<CustomerDto>>> GetActiveAsync()
    {
        await using var context = await CreateContextAsync();
        var customers = await context.Customers
            .Where(c => c.IsActive)
            .OrderBy(c => c.CustomerName)
            .Select(c => new CustomerDto
            {
                CustomerId = c.CustomerId,
                CustomerCode = c.CustomerCode,
                CustomerName = c.CustomerName,
                ContactPerson = c.ContactPerson,
                MobileNo = c.MobileNo,
                AlternateMobileNo = c.AlternateMobileNo,
                Email = c.Email,
                TaxRegistrationNumber = c.TaxRegistrationNumber,
                AddressLine1 = c.AddressLine1,
                AddressLine2 = c.AddressLine2,
                City = c.City,
                State = c.State,
                PostalCode = c.PostalCode,
                CreditLimit = c.CreditLimit,
                OpeningBalance = c.OpeningBalance,
                ImagePath = c.ImagePath,
                IsActive = c.IsActive
            })
            .ToListAsync();

        return ServiceResult<List<CustomerDto>>.Ok(customers);
    }

    private Task<ApplicationDbContext> CreateContextAsync()
    {
        return _contextFactory.CreateDbContextAsync();
    }
}
using Microsoft.EntityFrameworkCore;
using StoreProERP.Data;
using StoreProERP.Data.Context;
using StoreProERP.Data.Entities;
using StoreProERP.Services.Common;
using StoreProERP.Services.DTOs;
using StoreProERP.Services.Interfaces;
using StoreProERP.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoreProERP.Services.Implementations;

public class SalesReturnService : ISalesReturnService
{
    private readonly IDbContextFactory<ApplicationDbContext>
        _contextFactory;

    public SalesReturnService(
        IDbContextFactory<ApplicationDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<ServiceResult<string>>
        GenerateReturnNumberAsync()
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync();

        var lastReturnNo = await context.SalesReturns
            .OrderByDescending(x => x.SalesReturnId)
            .Select(x => x.ReturnNo)
            .FirstOrDefaultAsync();

        int nextNumber = 1;

        if (!string.IsNullOrWhiteSpace(lastReturnNo))
        {
            var numberPart =
                lastReturnNo
                    .Replace("SR-", "");

            if (int.TryParse(
                numberPart,
                out int lastNumber))
            {
                nextNumber = lastNumber + 1;
            }
        }

        string returnNo =
            $"SR-{nextNumber:D6}";

        return ServiceResult<string>.Ok(
            returnNo);
    }

    public async Task<ServiceResult<SalesReturnDto>>
        GetSaleForReturnAsync(int saleId)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync();

        var sale = await context.Sales
            .Include(x => x.Customer)
            .Include(x => x.Details)
                .ThenInclude(x => x.Product)
            .FirstOrDefaultAsync(x =>
                x.SaleId == saleId);

        if (sale == null)
        {
            return ServiceResult<SalesReturnDto>.Fail(
                "Sale not found.");
        }

        if (sale.IsCancelled)
        {
            return ServiceResult<SalesReturnDto>.Fail(
                "Cancelled sales cannot be returned.");
        }

        // Load quantities already returned
        var returnedQuantities =
            await context.SalesReturnDetails
                .Where(x =>
                    x.SalesReturn.SaleId == saleId)
                .GroupBy(x => x.ProductId)
                .Select(g => new
                {
                    ProductId = g.Key,
                    Quantity = g.Sum(x => x.Quantity)
                })
                .ToDictionaryAsync(
                    x => x.ProductId,
                    x => x.Quantity);

        var dto = new SalesReturnDto
        {
            SaleId = sale.SaleId,
            SaleNo = sale.SaleNo,
            ReturnDate = DateTime.Now,
            CustomerId = sale.CustomerId,
            CustomerName =
                sale.Customer.CustomerName,
            Details = new List<SalesReturnDetailDto>()
        };

        foreach (var detail in sale.Details)
        {
            returnedQuantities.TryGetValue(
                detail.ProductId,
                out decimal alreadyReturned);

            decimal returnable =
                detail.Quantity - alreadyReturned;

            // Don't show products that are
            // completely returned.
            if (returnable <= 0)
                continue;

            dto.Details.Add(
                new SalesReturnDetailDto
                {
                    ProductId =
                        detail.ProductId,

                    ProductName =
                        detail.Product.ProductName,

                    SoldQuantity =
                        detail.Quantity,

                    AlreadyReturnedQuantity =
                        alreadyReturned,

                    ReturnableQuantity =
                        returnable,

                    ReturnQuantity = 0,

                    SellingPrice =
                        detail.SellingPrice,

                    LineTotal = 0
                });
        }

        if (dto.Details.Count == 0)
        {
            return ServiceResult<SalesReturnDto>.Fail(
                "There is no quantity available to return for this sale.");
        }

        return ServiceResult<SalesReturnDto>.Ok(
            dto);
    }

    public async Task<ServiceResult<int>>        AddAsync(SalesReturnDto dto)
    {
        if (dto.Details == null ||
            dto.Details.Count == 0)
        {
            return ServiceResult<int>.Fail(
                "Please add at least one product to return.");
        }

        if (dto.SaleId <= 0)
        {
            return ServiceResult<int>.Fail(
                "Invalid sale.");
        }

        await using var context =
            await _contextFactory.CreateDbContextAsync();

        await using var transaction =
            await context.Database
                .BeginTransactionAsync();

        try
        {
            // Load original sale
            var sale = await context.Sales
                .FirstOrDefaultAsync(x =>
                    x.SaleId == dto.SaleId);

            if (sale == null)
            {
                await transaction.RollbackAsync();

                return ServiceResult<int>.Fail(
                    "Sale not found.");
            }

            if (sale.IsCancelled)
            {
                await transaction.RollbackAsync();

                return ServiceResult<int>.Fail(
                    "Cancelled sales cannot be returned.");
            }

            // Calculate quantities already returned
            var returnedQuantities =
                await context.SalesReturnDetails
                    .Where(x =>
                        x.SalesReturn.SaleId ==
                        dto.SaleId)
                    .GroupBy(x => x.ProductId)
                    .Select(g => new
                    {
                        ProductId = g.Key,
                        Quantity = g.Sum(x => x.Quantity)
                    })
                    .ToDictionaryAsync(
                        x => x.ProductId,
                        x => x.Quantity);

            // Load original sale details
            var saleDetails =
                await context.SaleDetails
                    .Where(x =>
                        x.SaleId == dto.SaleId)
                    .ToDictionaryAsync(
                        x => x.ProductId);

            // Load affected products
            var productIds =
                dto.Details
                    .Where(x =>
                        x.ReturnQuantity > 0)
                    .Select(x => x.ProductId)
                    .Distinct()
                    .ToList();

            if (productIds.Count == 0)
            {
                await transaction.RollbackAsync();

                return ServiceResult<int>.Fail(
                    "Please enter at least one return quantity.");
            }

            var products =
                await context.Products
                    .Where(x =>
                        productIds.Contains(x.ProductId))
                    .ToDictionaryAsync(
                        x => x.ProductId);

            // Validate all return quantities
            foreach (var item in dto.Details)
            {
                if (item.ReturnQuantity <= 0)
                    continue;

                if (!saleDetails.TryGetValue(
                    item.ProductId,
                    out var saleDetail))
                {
                    await transaction.RollbackAsync();

                    return ServiceResult<int>.Fail(
                        $"Product {item.ProductId} was not part of the original sale.");
                }

                returnedQuantities.TryGetValue(
                    item.ProductId,
                    out decimal alreadyReturned);

                decimal returnable =
                    saleDetail.Quantity -
                    alreadyReturned;

                if (item.ReturnQuantity >
                    returnable)
                {
                    await transaction.RollbackAsync();

                    return ServiceResult<int>.Fail(
                        $"Return quantity for " +
                        $"{item.ProductName} exceeds " +
                        $"the returnable quantity of " +
                        $"{returnable:0.###}.");
                }

                if (!products.ContainsKey(
                    item.ProductId))
                {
                    await transaction.RollbackAsync();

                    return ServiceResult<int>.Fail(
                        $"Product {item.ProductId} not found.");
                }
            }

            // Generate return number inside
            // the same transaction.
            var lastReturnNo =
                await context.SalesReturns
                    .OrderByDescending(
                        x => x.SalesReturnId)
                    .Select(x => x.ReturnNo)
                    .FirstOrDefaultAsync();

            int nextNumber = 1;

            if (!string.IsNullOrWhiteSpace(
                lastReturnNo))
            {
                var numberPart =
                    lastReturnNo.Replace(
                        "SR-", "");

                if (int.TryParse(
                    numberPart,
                    out int lastNumber))
                {
                    nextNumber =
                        lastNumber + 1;
                }
            }

            string returnNo =
                $"SR-{nextNumber:D6}";

            decimal totalAmount = 0;

            var salesReturn = new SalesReturn
            {
                ReturnNo = returnNo,
                ReturnDate =
                    dto.ReturnDate == default
                        ? DateTime.Now
                        : dto.ReturnDate,
                SaleId = sale.SaleId,
                CustomerId = sale.CustomerId,
                Remarks = dto.Remarks,
                TotalAmount = 0
            };

            context.SalesReturns.Add(
                salesReturn);

            await context.SaveChangesAsync();

            foreach (var item in dto.Details)
            {
                if (item.ReturnQuantity <= 0)
                    continue;

                var saleDetail =
                    saleDetails[item.ProductId];

                decimal lineTotal =
                    item.ReturnQuantity *
                    saleDetail.SellingPrice;

                var detail =
                    new SalesReturnDetail
                    {
                        SalesReturnId =
                            salesReturn.SalesReturnId,

                        ProductId =
                            item.ProductId,

                        Quantity =
                            item.ReturnQuantity,

                        SellingPrice =
                            saleDetail.SellingPrice,

                        LineTotal =
                            lineTotal
                    };

                context.SalesReturnDetails.Add(
                    detail);

                // Restore returned quantity
                products[item.ProductId]
                    .CurrentStock +=
                    item.ReturnQuantity;


                // Record stock movement
                StockMovementRecorder.Record(
                    context,
                    products[item.ProductId],
                    StockMovementType.SalesReturn,
                    salesReturn.ReturnNo,
                    salesReturn.SalesReturnId,
                    item.ReturnQuantity,
                    0,
                    $"Sales return " +
                    $"{salesReturn.ReturnNo}");


                totalAmount += lineTotal;
            }

            salesReturn.TotalAmount =
                totalAmount;

            await context.SaveChangesAsync();

            await transaction.CommitAsync();

            return ServiceResult<int>.Ok(
                salesReturn.SalesReturnId,
                "Sales return saved successfully.");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();

            return ServiceResult<int>.Fail(
                ex.Message);
        }
    }

    public async Task<ServiceResult<SalesReturnDto>> GetByIdAsync(
       int salesReturnId)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync();

        var salesReturn =
            await context.SalesReturns
                .Include(x => x.Sale)
                    .ThenInclude(x => x.Details)
                .Include(x => x.Customer)
                .Include(x => x.Details)
                    .ThenInclude(x => x.Product)
                .FirstOrDefaultAsync(x =>
                    x.SalesReturnId == salesReturnId);

        if (salesReturn == null)
        {
            return ServiceResult<SalesReturnDto>.Fail(
                "Sales return not found.");
        }

        // Get quantities returned by OTHER returns
        // belonging to the same sale.
        var previousReturns =
            await context.SalesReturns
                .Where(x =>
                    x.SaleId == salesReturn.SaleId &&
                    x.SalesReturnId != salesReturnId)
                .SelectMany(x => x.Details)
                .GroupBy(x => x.ProductId)
                .Select(g => new
                {
                    ProductId = g.Key,

                    AlreadyReturnedQuantity =
                        g.Sum(x => x.Quantity)
                })
                .ToDictionaryAsync(
                    x => x.ProductId,
                    x => x.AlreadyReturnedQuantity);

        var dto = new SalesReturnDto
        {
            SalesReturnId =
                salesReturn.SalesReturnId,

            ReturnNo =
                salesReturn.ReturnNo,

            ReturnDate =
                salesReturn.ReturnDate,

            SaleId =
                salesReturn.SaleId,

            SaleNo =
                salesReturn.Sale.SaleNo,

            CustomerId =
                salesReturn.CustomerId,

            CustomerName =
                salesReturn.Customer.CustomerName,

            TotalAmount =
                salesReturn.TotalAmount,

            Remarks =
                salesReturn.Remarks
        };

        foreach (var detail in salesReturn.Details)
        {
            var saleDetail =
                salesReturn.Sale.Details
                    .FirstOrDefault(x =>
                        x.ProductId == detail.ProductId);

            decimal soldQuantity =
                saleDetail?.Quantity ?? 0;

            decimal alreadyReturnedQuantity =
                previousReturns.TryGetValue(
                    detail.ProductId,
                    out var previousReturned)
                        ? previousReturned
                        : 0;

            decimal returnableQuantity =
                soldQuantity -
                alreadyReturnedQuantity;

            dto.Details.Add(
                new SalesReturnDetailDto
                {
                    SalesReturnDetailId =
                        detail.SalesReturnDetailId,

                    SalesReturnId =
                        detail.SalesReturnId,

                    ProductId =
                        detail.ProductId,

                    ProductName =
                        detail.Product.ProductName,

                    SoldQuantity =
                        soldQuantity,

                    AlreadyReturnedQuantity =
                        alreadyReturnedQuantity,

                    ReturnableQuantity =
                        returnableQuantity,

                    ReturnQuantity =
                        detail.Quantity,

                    SellingPrice =
                        detail.SellingPrice,

                    LineTotal =
                        detail.LineTotal
                });
        }

        return ServiceResult<SalesReturnDto>.Ok(dto);
    }

    public async Task<ServiceResult<List<SalesReturnDto>>>
        GetAllAsync()
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync();

        var returns =
            await context.SalesReturns
                .Include(x => x.Sale)
                .Include(x => x.Customer)
                .OrderByDescending(
                    x => x.ReturnDate)
                .Select(x => new SalesReturnDto
                {
                    SalesReturnId =
                        x.SalesReturnId,

                    ReturnNo =
                        x.ReturnNo,

                    ReturnDate =
                        x.ReturnDate,

                    SaleId =
                        x.SaleId,

                    SaleNo =
                        x.Sale.SaleNo,

                    CustomerId =
                        x.CustomerId,

                    CustomerName =
                        x.Customer.CustomerName,

                    TotalAmount =
                        x.TotalAmount,

                    Remarks =
                        x.Remarks
                })
                .ToListAsync();

        return ServiceResult<
            List<SalesReturnDto>>.Ok(
                returns);
    }
}

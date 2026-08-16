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

public class PurchaseReturnService
    : IPurchaseReturnService
{
    private readonly IDbContextFactory<ApplicationDbContext>
        _contextFactory;

    public PurchaseReturnService(
        IDbContextFactory<ApplicationDbContext>
            contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<ServiceResult<string>>        GenerateReturnNumberAsync()
    {
        await using var context =
            await _contextFactory
                .CreateDbContextAsync();

        var lastReturnNo =
            await context.PurchaseReturns
                .OrderByDescending(
                    x => x.PurchaseReturnId)
                .Select(x => x.ReturnNo)
                .FirstOrDefaultAsync();

        int nextNumber = 1;

        if (!string.IsNullOrWhiteSpace(
            lastReturnNo))
        {
            var numberPart =
                lastReturnNo.Replace(
                    "PR-", "");

            if (int.TryParse(
                numberPart,
                out int lastNumber))
            {
                nextNumber =
                    lastNumber + 1;
            }
        }

        string returnNo =
            $"PR-{nextNumber:D6}";

        return ServiceResult<string>.Ok(
            returnNo);
    }

    public async Task<        ServiceResult<PurchaseReturnDto>>        GetPurchaseForReturnAsync(            int purchaseId)
    {
        await using var context =
            await _contextFactory
                .CreateDbContextAsync();

        var purchase =
            await context.Purchases
                .Include(x => x.Supplier)
                .Include(x => x.PurchaseDetails)
                    .ThenInclude(x => x.Product)
                .FirstOrDefaultAsync(x =>
                    x.PurchaseId == purchaseId);

        if (purchase == null)
        {
            return ServiceResult<
                PurchaseReturnDto>.Fail(
                    "Purchase not found.");
        }

        if (purchase.IsCancelled)
        {
            return ServiceResult<
                PurchaseReturnDto>.Fail(
                    "Cancelled purchases cannot be returned.");
        }

        // Calculate quantities already returned
        var returnedQuantities =
            await context.PurchaseReturnDetails
                .Where(x =>
                    x.PurchaseReturn.PurchaseId ==
                    purchaseId)
                .GroupBy(x => x.ProductId)
                .Select(g => new
                {
                    ProductId = g.Key,
                    Quantity = g.Sum(
                        x => x.Quantity)
                })
                .ToDictionaryAsync(
                    x => x.ProductId,
                    x => x.Quantity);

        var dto =
            new PurchaseReturnDto
            {
                PurchaseId =
                    purchase.PurchaseId,

                PurchaseNo =
                    purchase.PurchaseNo,

                ReturnDate =
                    DateTime.Now,

                SupplierId =
                    purchase.SupplierId,

                SupplierName =
                    purchase.Supplier.SupplierName,

                Details =
                    new List<
                        PurchaseReturnDetailDto>()
            };

        foreach (var detail in
            purchase.PurchaseDetails)
        {
            returnedQuantities.TryGetValue(
                detail.ProductId,
                out decimal alreadyReturned);

            decimal returnable =
                detail.Quantity -
                alreadyReturned;

            if (returnable <= 0)
                continue;

            dto.Details.Add(
                new PurchaseReturnDetailDto
                {
                    ProductId =
                        detail.ProductId,

                    ProductName =
                        detail.Product.ProductName,

                    PurchasedQuantity =
                        detail.Quantity,

                    AlreadyReturnedQuantity =
                        alreadyReturned,

                    ReturnableQuantity =
                        returnable,

                    ReturnQuantity = 0,

                    PurchasePrice =
                        detail.PurchasePrice,

                    LineTotal = 0
                });
        }

        if (dto.Details.Count == 0)
        {
            return ServiceResult<
                PurchaseReturnDto>.Fail(
                    "There is no quantity available to return for this purchase.");
        }

        return ServiceResult<
            PurchaseReturnDto>.Ok(dto);
    }

    public async Task<ServiceResult<int>> AddAsync(PurchaseReturnDto dto)
    {
        if (dto.Details == null ||
            dto.Details.Count == 0)
        {
            return ServiceResult<int>.Fail(
                "Please add at least one product to return.");
        }

        if (dto.PurchaseId <= 0)
        {
            return ServiceResult<int>.Fail(
                "Invalid purchase.");
        }

        await using var context =
            await _contextFactory
                .CreateDbContextAsync();

        await using var transaction =
            await context.Database
                .BeginTransactionAsync();

        try
        {
            var purchase =
                await context.Purchases
                    .FirstOrDefaultAsync(x =>
                        x.PurchaseId ==
                        dto.PurchaseId);

            if (purchase == null)
            {
                await transaction.RollbackAsync();

                return ServiceResult<int>.Fail(
                    "Purchase not found.");
            }

            if (purchase.IsCancelled)
            {
                await transaction.RollbackAsync();

                return ServiceResult<int>.Fail(
                    "Cancelled purchases cannot be returned.");
            }

            // Already returned quantities
            var returnedQuantities =
                await context.PurchaseReturnDetails
                    .Where(x =>
                        x.PurchaseReturn.PurchaseId ==
                        dto.PurchaseId)
                    .GroupBy(x => x.ProductId)
                    .Select(g => new
                    {
                        ProductId = g.Key,
                        Quantity = g.Sum(
                            x => x.Quantity)
                    })
                    .ToDictionaryAsync(
                        x => x.ProductId,
                        x => x.Quantity);

            // Original purchase details
            var purchaseDetails =
                await context.PurchaseDetails
                    .Where(x =>
                        x.PurchaseId ==
                        dto.PurchaseId)
                    .ToDictionaryAsync(
                        x => x.ProductId);

            var productIds =
                dto.Details
                    .Where(x =>
                        x.ReturnQuantity > 0)
                    .Select(x =>
                        x.ProductId)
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
                        productIds.Contains(
                            x.ProductId))
                    .ToDictionaryAsync(
                        x => x.ProductId);

            // Validate every requested return
            foreach (var item in dto.Details)
            {
                if (item.ReturnQuantity <= 0)
                    continue;

                if (!purchaseDetails.TryGetValue(
                    item.ProductId,
                    out var purchaseDetail))
                {
                    await transaction.RollbackAsync();

                    return ServiceResult<int>.Fail(
                        $"Product {item.ProductId} was not part of the original purchase.");
                }

                returnedQuantities.TryGetValue(
                    item.ProductId,
                    out decimal alreadyReturned);

                decimal returnable =
                    purchaseDetail.Quantity -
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

                if (!products.TryGetValue(
                    item.ProductId,
                    out var product))
                {
                    await transaction.RollbackAsync();

                    return ServiceResult<int>.Fail(
                        $"Product {item.ProductId} not found.");
                }

                // Very important:
                // Purchase Return must not make
                // CurrentStock negative.
                if (product.CurrentStock <
                    item.ReturnQuantity)
                {
                    await transaction.RollbackAsync();

                    return ServiceResult<int>.Fail(
                        $"Purchase return cannot be completed.\n\n" +
                        $"Current stock of '{product.ProductName}' is " +
                        $"{product.CurrentStock:0.###}.\n\n" +
                        $"Required quantity to reverse is " +
                        $"{item.ReturnQuantity:0.###}.");
                }
            }

            // Generate return number
            var lastReturnNo =
                await context.PurchaseReturns
                    .OrderByDescending(
                        x => x.PurchaseReturnId)
                    .Select(x => x.ReturnNo)
                    .FirstOrDefaultAsync();

            int nextNumber = 1;

            if (!string.IsNullOrWhiteSpace(
                lastReturnNo))
            {
                var numberPart =
                    lastReturnNo.Replace(
                        "PR-", "");

                if (int.TryParse(
                    numberPart,
                    out int lastNumber))
                {
                    nextNumber =
                        lastNumber + 1;
                }
            }

            string returnNo =
                $"PR-{nextNumber:D6}";

            var purchaseReturn =
                new PurchaseReturn
                {
                    ReturnNo =
                        returnNo,

                    ReturnDate =
                        dto.ReturnDate ==
                        default
                            ? DateTime.Now
                            : dto.ReturnDate,

                    PurchaseId =
                        purchase.PurchaseId,

                    SupplierId =
                        purchase.SupplierId,

                    Remarks =
                        dto.Remarks,

                    TotalAmount = 0
                };

            context.PurchaseReturns.Add(
                purchaseReturn);

            await context.SaveChangesAsync();

            decimal totalAmount = 0;

            foreach (var item in dto.Details)
            {
                if (item.ReturnQuantity <= 0)
                    continue;

                var purchaseDetail =
                    purchaseDetails[
                        item.ProductId];

                decimal lineTotal =
                    item.ReturnQuantity *
                    purchaseDetail.PurchasePrice;

                var detail =
                    new PurchaseReturnDetail
                    {
                        PurchaseReturnId =
                            purchaseReturn
                                .PurchaseReturnId,

                        ProductId =
                            item.ProductId,

                        Quantity =
                            item.ReturnQuantity,

                        PurchasePrice =
                            purchaseDetail
                                .PurchasePrice,

                        LineTotal =
                            lineTotal
                    };

                context.PurchaseReturnDetails
                    .Add(detail);

                // IMPORTANT:
                // Purchase Return removes stock.
                products[item.ProductId]
                    .CurrentStock -=
                    item.ReturnQuantity;

                // Record stock movement
                StockMovementRecorder.Record(
                    context,
                    products[item.ProductId],
                    StockMovementType.PurchaseReturn,
                    purchaseReturn.ReturnNo,
                    purchaseReturn.PurchaseReturnId,
                    0,
                    item.ReturnQuantity,
                    $"Purchase return " +
                    $"{purchaseReturn.ReturnNo}");

                totalAmount +=
                    lineTotal;
            }

            purchaseReturn.TotalAmount =
                totalAmount;

            await context.SaveChangesAsync();

            await transaction.CommitAsync();

            return ServiceResult<int>.Ok(
                purchaseReturn.PurchaseReturnId,
                "Purchase return saved successfully.");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();

            return ServiceResult<int>.Fail(
                ex.Message);
        }
    }

    public async Task<ServiceResult<PurchaseReturnDto>> GetByIdAsync(    int purchaseReturnId)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync();

        // Load the selected purchase return
        var purchaseReturn =
            await context.PurchaseReturns
                .Include(x => x.Purchase)
                    .ThenInclude(x => x.PurchaseDetails)
                .Include(x => x.Supplier)
                .Include(x => x.Details)
                    .ThenInclude(x => x.Product)
                .FirstOrDefaultAsync(x =>
                    x.PurchaseReturnId == purchaseReturnId);

        if (purchaseReturn == null)
        {
            return ServiceResult<
                PurchaseReturnDto>.Fail(
                    "Purchase return not found.");
        }

        // Load previous returns for the same purchase.
        // The current return is excluded.
        var previousReturns =
            await context.PurchaseReturns
                .Where(x =>
                    x.PurchaseId ==
                        purchaseReturn.PurchaseId
                    &&
                    x.PurchaseReturnId <
                        purchaseReturn.PurchaseReturnId)
                .Include(x => x.Details)
                .ToListAsync();

        var dto =
            new PurchaseReturnDto
            {
                PurchaseReturnId =
                    purchaseReturn.PurchaseReturnId,

                ReturnNo =
                    purchaseReturn.ReturnNo,

                ReturnDate =
                    purchaseReturn.ReturnDate,

                PurchaseId =
                    purchaseReturn.PurchaseId,

                PurchaseNo =
                    purchaseReturn.Purchase.PurchaseNo,

                SupplierId =
                    purchaseReturn.SupplierId,

                SupplierName =
                    purchaseReturn.Supplier.SupplierName,

                TotalAmount =
                    purchaseReturn.TotalAmount,

                Remarks =
                    purchaseReturn.Remarks
            };

        foreach (var detail in purchaseReturn.Details)
        {
            // Find the original purchase detail
            var purchaseDetail =
                purchaseReturn.Purchase.PurchaseDetails
                    .FirstOrDefault(x =>
                        x.ProductId == detail.ProductId);

            decimal purchasedQuantity =
                purchaseDetail?.Quantity ?? 0;

            // Calculate quantity returned BEFORE
            // this particular Purchase Return.
            decimal alreadyReturnedQuantity =
                previousReturns
                    .SelectMany(x => x.Details)
                    .Where(x =>
                        x.ProductId == detail.ProductId)
                    .Sum(x => x.Quantity);

            decimal returnableQuantity =
                purchasedQuantity -
                alreadyReturnedQuantity;

            dto.Details.Add(
                new PurchaseReturnDetailDto
                {
                    PurchaseReturnDetailId =
                        detail.PurchaseReturnDetailId,

                    PurchaseReturnId =
                        detail.PurchaseReturnId,

                    ProductId =
                        detail.ProductId,

                    ProductName =
                        detail.Product.ProductName,

                    PurchasedQuantity =
                        purchasedQuantity,

                    AlreadyReturnedQuantity =
                        alreadyReturnedQuantity,

                    ReturnableQuantity =
                        returnableQuantity,

                    ReturnQuantity =
                        detail.Quantity,

                    PurchasePrice =
                        detail.PurchasePrice,

                    LineTotal =
                        detail.LineTotal
                });
        }

        return ServiceResult<
            PurchaseReturnDto>.Ok(dto);
    }

    public async Task<    ServiceResult<List<PurchaseReturnDto>>>   GetAllAsync()
    {
        await using var context =
            await _contextFactory
                .CreateDbContextAsync();

        var returns =
            await context.PurchaseReturns
                .Include(x => x.Purchase)
                .Include(x => x.Supplier)
                .OrderByDescending(
                    x => x.ReturnDate)
                .Select(x =>
                    new PurchaseReturnDto
                    {
                        PurchaseReturnId =
                            x.PurchaseReturnId,

                        ReturnNo =
                            x.ReturnNo,

                        ReturnDate =
                            x.ReturnDate,

                        PurchaseId =
                            x.PurchaseId,

                        PurchaseNo =
                            x.Purchase.PurchaseNo,

                        SupplierId =
                            x.SupplierId,

                        SupplierName =
                            x.Supplier.SupplierName,

                        TotalAmount =
                            x.TotalAmount,

                        Remarks =
                            x.Remarks
                    })
                .ToListAsync();

        return ServiceResult<
            List<PurchaseReturnDto>>.Ok(
                returns);
    }
}

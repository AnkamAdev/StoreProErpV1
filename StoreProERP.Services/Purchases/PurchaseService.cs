using Microsoft.EntityFrameworkCore;
using StoreProERP.Data.Context;
using StoreProERP.Data.Entities;
using StoreProERP.Services.Common;
using StoreProERP.Services.DTOs;
using StoreProERP.Services.Interfaces;
using StoreProERP.Shared.Enums;

namespace StoreProERP.Services.Purchases;

public class PurchaseService : IPurchaseService
{
    private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

    public PurchaseService(IDbContextFactory<ApplicationDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }  

    public async Task<ServiceResult> AddAsync(PurchaseDto dto)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync();

        if (dto.Details == null || dto.Details.Count == 0)
            return ServiceResult.Fail(
                "Please add at least one product.");

        if (dto.SupplierId <= 0)
            return ServiceResult.Fail(
                "Please select a supplier.");

        await using var transaction =
            await context.Database.BeginTransactionAsync();

        try
        {
            var purchase = new Purchase
            {
                PurchaseNo = dto.PurchaseNo,
                PurchaseDate = dto.PurchaseDate,
                SupplierId = dto.SupplierId,
                InvoiceNo = dto.InvoiceNo,
                Remarks = dto.Remarks,
                TotalAmount = dto.TotalAmount,
                IsCancelled = false
            };

            context.Purchases.Add(purchase);

            await context.SaveChangesAsync();

            foreach (var item in dto.Details)
            {
                var detail = new PurchaseDetail
                {
                    PurchaseId = purchase.PurchaseId,

                    ProductId = item.ProductId,

                    Quantity = item.Quantity,

                    PurchasePrice = item.PurchasePrice,

                    LineTotal = item.LineTotal
                };

                context.PurchaseDetails.Add(detail);

                var product =
                    await context.Products
                        .FirstOrDefaultAsync(x =>
                            x.ProductId == item.ProductId);

                if (product == null)
                {
                    throw new Exception(
                        $"Product {item.ProductId} not found.");
                }

                // -------------------------------------------------
                // Update current stock
                // -------------------------------------------------

                product.CurrentStock += item.Quantity;

                // -------------------------------------------------
                // Record stock movement
                // -------------------------------------------------

                StockMovementRecorder.Record(
                    context,
                    product,
                    StockMovementType.Purchase,
                    purchase.PurchaseNo,
                    purchase.PurchaseId,
                    item.Quantity,
                    0,
                    $"Purchase {purchase.PurchaseNo}");
            }

            await context.SaveChangesAsync();

            await transaction.CommitAsync();

            return ServiceResult.Ok(
                "Purchase saved successfully.");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();

            return ServiceResult.Fail(ex.Message);
        }
    }

    public async Task<ServiceResult> CancelAsync(int purchaseId)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        await using var transaction =
            await context.Database.BeginTransactionAsync();

        try
        {
            var purchase = await context.Purchases
                .Include(p => p.PurchaseDetails)
                .FirstOrDefaultAsync(x =>
                    x.PurchaseId == purchaseId);

            if (purchase == null)
                return ServiceResult.Fail("Purchase not found.");

            if (purchase.IsCancelled)
                return ServiceResult.Fail(
                    "Purchase already cancelled.");

            foreach (var item in purchase.PurchaseDetails)
            {
                var product = await context.Products
                    .FirstAsync(x =>
                        x.ProductId == item.ProductId);

                product.CurrentStock -= item.Quantity;
            }
            purchase.IsCancelled = true;

            await context.SaveChangesAsync();

            await transaction.CommitAsync();

            return ServiceResult.Ok(
                "Purchase cancelled successfully.");
        }

        catch (Exception ex)
        {
            await transaction.RollbackAsync();

            return ServiceResult.Fail(ex.Message);
        }
    }

    public async Task<ServiceResult> CancelPurchaseAsync(    int purchaseId)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync();

        await using var transaction =
            await context.Database.BeginTransactionAsync();

        try
        {
            var purchase =
                await context.Purchases
                    .Include(x => x.PurchaseDetails)
                    .FirstOrDefaultAsync(x =>
                        x.PurchaseId == purchaseId);

            if (purchase == null)
                return ServiceResult.Fail(
                    "Purchase not found.");

            if (purchase.IsCancelled)
                return ServiceResult.Fail(
                    "Purchase is already cancelled.");

            // -------------------------------------------------
            // Load all affected products
            // -------------------------------------------------

            var productIds =
                purchase.PurchaseDetails
                    .Select(x => x.ProductId)
                    .Distinct()
                    .ToList();

            var products =
                await context.Products
                    .Where(x =>
                        productIds.Contains(x.ProductId))
                    .ToDictionaryAsync(
                        x => x.ProductId);

            // -------------------------------------------------
            // Validate stock before making any changes
            // -------------------------------------------------

            foreach (var detail in
                purchase.PurchaseDetails)
            {
                if (!products.TryGetValue(
                    detail.ProductId,
                    out var product))
                {
                    await transaction.RollbackAsync();

                    return ServiceResult.Fail(
                        $"Product not found " +
                        $"(Id: {detail.ProductId}).");
                }

                if (product.CurrentStock <
                    detail.Quantity)
                {
                    await transaction.RollbackAsync();

                    return ServiceResult.Fail(
                        $"Purchase cannot be cancelled.\n\n" +
                        $"Current stock of " +
                        $"'{product.ProductName}' is " +
                        $"{product.CurrentStock:0.###}.\n\n" +
                        $"Required stock to reverse is " +
                        $"{detail.Quantity:0.###}.");
                }
            }

            // -------------------------------------------------
            // Reverse stock and record movements
            // -------------------------------------------------

            foreach (var detail in
                purchase.PurchaseDetails)
            {
                var product =
                    products[detail.ProductId];

                // Reverse the purchase
                product.CurrentStock -=
                    detail.Quantity;

                // Record stock movement
                StockMovementRecorder.Record(
                    context,
                    product,
                    StockMovementType.PurchaseCancellation,
                    purchase.PurchaseNo,
                    purchase.PurchaseId,
                    0,
                    detail.Quantity,
                    $"Purchase cancellation " +
                    $"{purchase.PurchaseNo}");
            }

            // -------------------------------------------------
            // Mark purchase cancelled
            // -------------------------------------------------

            purchase.IsCancelled = true;

            await context.SaveChangesAsync();

            await transaction.CommitAsync();

            return ServiceResult.Ok(
                "Purchase cancelled successfully.");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();

            return ServiceResult.Fail(
                ex.Message);
        }
    }

    // Methods go here...   

    public Task<ServiceResult<string>> GeneratePurchaseNumberAsync()
    {
        try
        {
            string purchaseNo =
                $"PI-{DateTime.Now:yyyyMMdd-HHmmss-fff}";

            return Task.FromResult(
                ServiceResult<string>.Ok(
                    purchaseNo));
        }
        catch (Exception ex)
        {
            return Task.FromResult(
                ServiceResult<string>.Fail(
                    ex.Message));
        }
    }

    public async Task<ServiceResult<List<PurchaseDto>>> GetAllAsync()
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        var purchases = await context.Purchases
            .Include(p => p.Supplier)
            .OrderByDescending(p => p.PurchaseDate)
            .Select(p => new PurchaseDto
            {
                PurchaseId = p.PurchaseId,

                PurchaseNo = p.PurchaseNo,

                PurchaseDate = p.PurchaseDate,

                SupplierId = p.SupplierId,

                SupplierName = p.Supplier.SupplierName,

                InvoiceNo = p.InvoiceNo,

                TotalAmount = p.TotalAmount,

                Remarks = p.Remarks,

                IsCancelled = p.IsCancelled
            })
            .ToListAsync();

        return ServiceResult<List<PurchaseDto>>.Ok(purchases);
    }

    public async Task<ServiceResult<PurchaseDto>> GetByIdAsync(int purchaseId)
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            var purchase = await context.Purchases
                .Include(x => x.Supplier)
                .Include(x => x.PurchaseDetails)
                    .ThenInclude(d => d.Product)
                        .ThenInclude(p => p.Unit)
                .FirstOrDefaultAsync(x =>
                    x.PurchaseId == purchaseId);

            if (purchase == null)
                return ServiceResult<PurchaseDto>
                    .Fail("Purchase not found.");

            PurchaseDto dto = new()
            {
                PurchaseId = purchase.PurchaseId,
                PurchaseNo = purchase.PurchaseNo,
                PurchaseDate = purchase.PurchaseDate,
                SupplierId = purchase.SupplierId,
                SupplierName = purchase.Supplier.SupplierName,
                InvoiceNo = purchase.InvoiceNo,
                TotalAmount = purchase.TotalAmount,
                Remarks = purchase.Remarks,
                IsCancelled = purchase.IsCancelled
            };

            foreach (var detail in purchase.PurchaseDetails)
            {
                dto.Details.Add(new PurchaseDetailDto
                {
                    PurchaseDetailId = detail.PurchaseDetailId,

                    ProductId = detail.ProductId,

                    ProductCode = detail.Product.ProductCode,

                    ProductName = detail.Product.ProductName,

                    UnitName = detail.Product.Unit.UnitName,

                    Quantity = detail.Quantity,

                    PurchasePrice = detail.PurchasePrice,

                    LineTotal = detail.LineTotal
                });
            }

            return ServiceResult<PurchaseDto>.Ok(dto);
        }
        catch (Exception ex)
        {
            return ServiceResult<PurchaseDto>.Fail(ex.Message);
        }
    }

    public async Task<ServiceResult<List<PurchaseDto>>> SearchAsync(
      string? purchaseNo,
      int? supplierId,
      DateTime? fromDate,
      DateTime? toDate,
      bool includeCancelled)
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            IQueryable<Purchase> query = context.Purchases
                .Include(x => x.Supplier);

            if (!includeCancelled)
            {
                query = query.Where(x => !x.IsCancelled);
            }

            if (!string.IsNullOrWhiteSpace(purchaseNo))
            {
                query = query.Where(x =>
                    x.PurchaseNo.Contains(purchaseNo));
            }

            if (supplierId.HasValue)
            {
                query = query.Where(x =>
                    x.SupplierId == supplierId.Value);
            }

            if (fromDate.HasValue)
            {
                DateTime from = fromDate.Value.Date;

                query = query.Where(x =>
                    x.PurchaseDate >= from);
            }

            if (toDate.HasValue)
            {
                DateTime to = toDate.Value.Date.AddDays(1);

                query = query.Where(x =>
                    x.PurchaseDate < to);
            }

            List<Purchase> purchases = await query
                .OrderByDescending(x => x.PurchaseDate)
                .ThenByDescending(x => x.PurchaseId)
                .ToListAsync();

            List<PurchaseDto> dto = purchases
                .Select(x => new PurchaseDto
                {
                    PurchaseId = x.PurchaseId,
                    PurchaseNo = x.PurchaseNo,
                    PurchaseDate = x.PurchaseDate,
                    SupplierId = x.SupplierId,
                    SupplierName = x.Supplier.SupplierName,
                    InvoiceNo = x.InvoiceNo,
                    TotalAmount = x.TotalAmount,
                    Remarks = x.Remarks,
                    IsCancelled = x.IsCancelled
                })
                .ToList();

            return ServiceResult<List<PurchaseDto>>
                .Ok(dto);
        }
        catch (Exception ex)
        {
            return ServiceResult<List<PurchaseDto>>
                .Fail(ex.Message);
        }
    }



}


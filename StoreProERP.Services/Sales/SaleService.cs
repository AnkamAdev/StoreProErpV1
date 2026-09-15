using Microsoft.EntityFrameworkCore;
using StoreProERP.Data.Context;
using StoreProERP.Services.Common;
using StoreProERP.Services.DTOs;
using StoreProERP.Shared.Enums;

namespace StoreProERP.Services.Sales;

public class SaleService : ISaleService
{
    private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

    public SaleService(IDbContextFactory<ApplicationDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }
    // for future update , if we want to generate sale number with date prefix
    //public async Task<ServiceResult<string>> GenerateSaleNumberAsync()
    //{
    //    string prefix = "SAL";

    //    string today =
    //        DateTime.Today.ToString("yyyyMMdd");

    //    string baseNumber = $"{prefix}-{today}-";

    //    int count = await _context.Sales
    //        .CountAsync(x =>
    //            x.SaleNo.StartsWith(baseNumber));

    //    string saleNo =
    //        $"{baseNumber}{(count + 1):0000}";

    //    return ServiceResult<string>.Ok(saleNo);
    //}

    //public async Task<ServiceResult<string>> GenerateSaleNumberAsync()
    //{
    //    await using var context = await _contextFactory.CreateDbContextAsync();

    //    int count = await context.Sales.CountAsync();

    //    string number = $"SAL{(count + 1):000000}";

    //    return ServiceResult<string>.Ok(number);
    //}

    public Task<ServiceResult<string>> GenerateSaleNumberAsync()
    {
        try
        {
            string saleNo =
                $"SI-{DateTime.Now:yyyyMMdd-HHmmss-fff}";

            return Task.FromResult(
                ServiceResult<string>.Ok(
                    saleNo));
        }
        catch (Exception ex)
        {
            return Task.FromResult(
                ServiceResult<string>.Fail(
                    ex.Message));
        }
    }

    public async Task<ServiceResult<int>> AddAsync(SaleDto dto)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync();

        if (dto.Details == null || dto.Details.Count == 0)
            return ServiceResult<int>.Fail(
                "Please add at least one product.");

        if (dto.CustomerId <= 0)
            return ServiceResult<int>.Fail(
                "Please select a customer.");

        await using var transaction =
            await context.Database.BeginTransactionAsync();

        try
        {
            var sale = new Sale
            {
                SaleNo = dto.SaleNo,
                SaleDate = dto.SaleDate,
                CustomerId = dto.CustomerId,
                InvoiceNo = dto.SaleNo,
                Remarks = dto.Remarks,
                TotalAmount = dto.TotalAmount,
                IsCancelled = false
            };

            context.Sales.Add(sale);

            await context.SaveChangesAsync();

            // Load all affected products in one query
            var productIds = dto.Details
                .Select(x => x.ProductId)
                .Distinct()
                .ToList();

            var products = await context.Products
                .Where(x =>
                    productIds.Contains(x.ProductId))
                .ToDictionaryAsync(x => x.ProductId);

            foreach (var item in dto.Details)
            {
                if (!products.TryGetValue(
                    item.ProductId,
                    out var product))
                {
                    await transaction.RollbackAsync();

                    return ServiceResult<int>.Fail(
                        $"Product {item.ProductId} not found.");
                }

                // -------------------------------------------------
                // Validate stock
                // -------------------------------------------------

                if (product.CurrentStock < item.Quantity)
                {
                    await transaction.RollbackAsync();

                    return ServiceResult<int>.Fail(
                        $"Insufficient stock for " +
                        $"{product.ProductName}.");
                }

                // -------------------------------------------------
                // Create Sale Detail
                // -------------------------------------------------

                var detail = new SaleDetail
                {
                    SaleId = sale.SaleId,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    SellingPrice = item.SellingPrice,
                    LineTotal = item.LineTotal
                };

                context.SaleDetails.Add(detail);

                // -------------------------------------------------
                // Reduce current stock
                // -------------------------------------------------

                product.CurrentStock -= item.Quantity;

                // -------------------------------------------------
                // Record Stock Movement
                // -------------------------------------------------

                StockMovementRecorder.Record(
                    context,
                    product,
                    StockMovementType.Sale,
                    sale.SaleNo,
                    sale.SaleId,
                    0,
                    item.Quantity,
                    $"Sale {sale.SaleNo}");
            }

            await context.SaveChangesAsync();

            await transaction.CommitAsync();

            return ServiceResult<int>.Ok(
                sale.SaleId,
                "Sale saved successfully.");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();

            return ServiceResult<int>.Fail(
                ex.Message);
        }
    }

    public async Task<ServiceResult<List<SaleDto>>> GetAllAsync()
    {
        await using var context =
    await _contextFactory.CreateDbContextAsync();

        var sales = await context.Sales
            .Include(x => x.Customer)
            .OrderByDescending(x => x.SaleDate)
            .Select(x => new SaleDto
            {
                SaleId = x.SaleId,
                SaleNo = x.SaleNo,
                SaleDate = x.SaleDate,
                CustomerId = x.CustomerId,
                CustomerName = x.Customer.CustomerName,
                InvoiceNo = x.SaleNo,
                TotalAmount = x.TotalAmount,
                Remarks = x.Remarks,
                IsCancelled = x.IsCancelled
            })
            .ToListAsync();

        return ServiceResult<List<SaleDto>>.Ok(sales);
    }

    public async Task<ServiceResult<SaleDto>> GetByIdAsync(int saleId)
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            var sale = await context.Sales
                .Include(x => x.Customer)
                .Include(x => x.Details)
                    .ThenInclude(d => d.Product)
                        .ThenInclude(p => p.Unit)
                .FirstOrDefaultAsync(x =>
                    x.SaleId == saleId);

            if (sale == null)
                return ServiceResult<SaleDto>
                    .Fail("Sale not found.");

            SaleDto dto = new()
            {
                SaleId = sale.SaleId,
                SaleNo = sale.SaleNo,
                SaleDate = sale.SaleDate,
                CustomerId = sale.CustomerId,
                CustomerName = sale.Customer.CustomerName,
                InvoiceNo = sale.SaleNo,
                TotalAmount = sale.TotalAmount,
                Remarks = sale.Remarks,
                IsCancelled = sale.IsCancelled
            };

            foreach (var detail in sale.Details)
            {
                dto.Details.Add(new SaleDetailDto
                {
                    SaleDetailId = detail.SaleDetailId,

                    ProductId = detail.ProductId,

                    ProductCode = detail.Product.ProductCode,

                    ProductName = detail.Product.ProductName,

                    UnitName = detail.Product.Unit.UnitName,

                    Quantity = detail.Quantity,

                    SellingPrice = detail.SellingPrice,

                    LineTotal = detail.LineTotal
                });
            }

            return ServiceResult<SaleDto>.Ok(dto);
        }
        catch (Exception ex)
        {
            return ServiceResult<SaleDto>
                .Fail(ex.Message);
        }
    }

    public async Task<ServiceResult<List<SaleDto>>> SearchAsync(
        SaleSearchDto search)
    {
        try
        {
            await using var context =
    await _contextFactory.CreateDbContextAsync();

            IQueryable<Sale> query = context.Sales
                .Include(x => x.Customer);

            if (!search.IncludeCancelled)
            {
                query = query.Where(x => !x.IsCancelled);
            }

            if (!string.IsNullOrWhiteSpace(search.SaleNo))
            {
                query = query.Where(x =>
                    x.SaleNo.Contains(search.SaleNo));
            }

            if (search.CustomerId.HasValue)
            {
                query = query.Where(x =>
                    x.CustomerId == search.CustomerId.Value);
            }

            if (search.FromDate.HasValue)
            {
                DateTime from = search.FromDate.Value.Date;

                query = query.Where(x =>
                    x.SaleDate >= from);
            }

            if (search.ToDate.HasValue)
            {
                DateTime to = search.ToDate.Value.Date.AddDays(1);

                query = query.Where(x =>
                    x.SaleDate < to);
            }

            List<Sale> sales = await query
                .OrderByDescending(x => x.SaleDate)
                .ThenByDescending(x => x.SaleId)
                .ToListAsync();

            List<SaleDto> dto = sales
                .Select(x => new SaleDto
                {
                    SaleId = x.SaleId,
                    SaleNo = x.SaleNo,
                    SaleDate = x.SaleDate,
                    CustomerId = x.CustomerId,
                    CustomerName = x.Customer.CustomerName,
                    InvoiceNo = x.SaleNo,
                    TotalAmount = x.TotalAmount,
                    Remarks = x.Remarks,
                    IsCancelled = x.IsCancelled
                })
                .ToList();

            return ServiceResult<List<SaleDto>>.Ok(dto);
        }
        catch (Exception ex)
        {
            return ServiceResult<List<SaleDto>>
                .Fail(ex.Message);
        }
    }

    public async Task<ServiceResult> CancelSaleAsync(int saleId)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync();

        await using var transaction =
            await context.Database.BeginTransactionAsync();

        try
        {
            var sale = await context.Sales
                .Include(x => x.Details)
                .FirstOrDefaultAsync(x =>
                    x.SaleId == saleId);

            if (sale == null)
                return ServiceResult.Fail(
                    "Sale not found.");

            if (sale.IsCancelled)
                return ServiceResult.Fail(
                    "Sale is already cancelled.");

            // -------------------------------------------------
            // Load all affected products
            // -------------------------------------------------

            var productIds = sale.Details
                .Select(x => x.ProductId)
                .Distinct()
                .ToList();

            var products = await context.Products
                .Where(x =>
                    productIds.Contains(x.ProductId))
                .ToDictionaryAsync(x => x.ProductId);

            // -------------------------------------------------
            // Validate products
            // -------------------------------------------------

            foreach (var detail in sale.Details)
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
            }

            // -------------------------------------------------
            // Restore stock and record movement
            // -------------------------------------------------

            foreach (var detail in sale.Details)
            {
                var product =
                    products[detail.ProductId];

                // Restore the stock removed by the sale
                product.CurrentStock +=
                    detail.Quantity;

                // Record stock movement
                StockMovementRecorder.Record(
                    context,
                    product,
                    StockMovementType.SalesCancellation,
                    sale.SaleNo,
                    sale.SaleId,
                    detail.Quantity,
                    0,
                    $"Sales cancellation " +
                    $"{sale.SaleNo}");
            }

            // -------------------------------------------------
            // Mark sale cancelled
            // -------------------------------------------------

            sale.IsCancelled = true;

            await context.SaveChangesAsync();

            await transaction.CommitAsync();

            return ServiceResult.Ok(
                "Sale cancelled successfully.");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();

            return ServiceResult.Fail(
                ex.Message);
        }
    }

    public async Task<ServiceResult<InvoiceDto>> GetInvoiceAsync(int saleId)
    {
        try
        {
            await using var context =
    await _contextFactory.CreateDbContextAsync();

            var sale = await context.Sales
                .Include(x => x.Customer)
                .Include(x => x.Details)
                    .ThenInclude(x => x.Product)
                        .ThenInclude(x => x.Unit)
                .FirstOrDefaultAsync(x => x.SaleId == saleId);

            if (sale == null)
            {
                return ServiceResult<InvoiceDto>
                    .Fail("Sale not found.");
            }

            if (sale.IsCancelled)
            {
                return ServiceResult<InvoiceDto>
                    .Fail("Cannot print an invoice for a cancelled sale.");
            }

            InvoiceDto invoice = new()
            {
                CompanyName = "STOREPRO ERP",

                CompanyAddress = "Vijayawada, Andhra Pradesh",

                InvoiceNo = sale.SaleNo,

                InvoiceDate = sale.SaleDate,

                CustomerName = sale.Customer?.CustomerName ?? "Cash Customer",

                CustomerEmail = sale.Customer?.Email ?? string.Empty,

                CustomerPhone = sale.Customer?.MobileNo ?? string.Empty,

                CustomerAddress = sale.Customer?.AddressLine1 ?? string.Empty,

                GrandTotal = sale.TotalAmount
            };

            foreach (var detail in sale.Details)
            {
                invoice.Items.Add(new InvoiceItemDto
                {
                    ProductCode = detail.Product.ProductCode,

                    ProductName = detail.Product.ProductName,

                    UnitName = detail.Product.Unit?.UnitName
                               ?? string.Empty,

                    Quantity = detail.Quantity,

                    Rate = detail.SellingPrice,

                    Amount = detail.LineTotal
                });
            }

            return ServiceResult<InvoiceDto>.Ok(invoice);
        }
        catch (Exception ex)
        {
            return ServiceResult<InvoiceDto>
                .Fail(ex.Message);
        }
    }
}
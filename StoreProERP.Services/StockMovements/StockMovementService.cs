using Microsoft.EntityFrameworkCore;
using StoreProERP.Data;
using StoreProERP.Data.Context;
using StoreProERP.Services.Common;
using StoreProERP.Services.DTOs;
using StoreProERP.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoreProERP.Services.Implementations;

public class StockMovementService
    : IStockMovementService
{
    private readonly IDbContextFactory<ApplicationDbContext>
        _contextFactory;

    public StockMovementService(
        IDbContextFactory<ApplicationDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<ServiceResult<List<StockMovementDto>>>
        GetAllAsync()
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync();

        var movements =
            await context.StockMovements
                .AsNoTracking()
                .Include(x => x.Product)
                    .ThenInclude(x => x.Unit)
                .OrderByDescending(x => x.MovementDate)
                .ThenByDescending(x => x.StockMovementId)
                .Select(x => new StockMovementDto
                {
                    StockMovementId =
                        x.StockMovementId,

                    ProductId =
                        x.ProductId,

                    ProductCode =
                        x.Product.ProductCode,

                    ProductName =
                        x.Product.ProductName,

                    UnitName =
                        x.Product.Unit.UnitName,

                    MovementDate =
                        x.MovementDate,

                    MovementType =
                        x.MovementType,

                    ReferenceNo =
                        x.ReferenceNo,

                    ReferenceId =
                        x.ReferenceId,

                    QuantityIn =
                        x.QuantityIn,

                    QuantityOut =
                        x.QuantityOut,

                    Balance =
                        x.Balance,

                    Remarks =
                        x.Remarks,

                    CreatedDate =
                        x.CreatedDate
                })
                .ToListAsync();

        return ServiceResult<List<StockMovementDto>>
            .Ok(movements);
    }

    public async Task<ServiceResult<List<StockMovementDto>>>
        SearchAsync(
            StockMovementSearchDto search)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync();

        var query =
            context.StockMovements
                .AsNoTracking()
                .Include(x => x.Product)
                    .ThenInclude(x => x.Unit)
                .AsQueryable();

        if (search.ProductId.HasValue)
        {
            query = query.Where(x =>
                x.ProductId ==
                search.ProductId.Value);
        }

        if (search.FromDate.HasValue)
        {
            var fromDate =
                search.FromDate.Value.Date;

            query = query.Where(x =>
                x.MovementDate >= fromDate);
        }

        if (search.ToDate.HasValue)
        {
            var toDate =
                search.ToDate.Value.Date.AddDays(1);

            query = query.Where(x =>
                x.MovementDate < toDate);
        }

        if (search.MovementType.HasValue)
        {
            query = query.Where(x =>
                x.MovementType ==
                search.MovementType.Value);
        }

        if (!string.IsNullOrWhiteSpace(
            search.ReferenceNo))
        {
            var reference =
                search.ReferenceNo.Trim();

            query = query.Where(x =>
                x.ReferenceNo.Contains(reference));
        }

        var movements =
            await query
                .OrderByDescending(x => x.MovementDate)
                .ThenByDescending(x => x.StockMovementId)
                .Select(x => new StockMovementDto
                {
                    StockMovementId =
                        x.StockMovementId,

                    ProductId =
                        x.ProductId,

                    ProductCode =
                        x.Product.ProductCode,

                    ProductName =
                        x.Product.ProductName,

                    UnitName =
                        x.Product.Unit.UnitName,

                    MovementDate =
                        x.MovementDate,

                    MovementType =
                        x.MovementType,

                    ReferenceNo =
                        x.ReferenceNo,

                    ReferenceId =
                        x.ReferenceId,

                    QuantityIn =
                        x.QuantityIn,

                    QuantityOut =
                        x.QuantityOut,

                    Balance =
                        x.Balance,

                    Remarks =
                        x.Remarks,

                    CreatedDate =
                        x.CreatedDate
                })
                .ToListAsync();

        return ServiceResult<List<StockMovementDto>>
            .Ok(movements);
    }

    public async Task<ServiceResult<StockMovementDto>>
        GetByIdAsync(int stockMovementId)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync();

        var movement =
            await context.StockMovements
                .AsNoTracking()
                .Include(x => x.Product)
                    .ThenInclude(x => x.Unit)
                .Where(x =>
                    x.StockMovementId ==
                    stockMovementId)
                .Select(x => new StockMovementDto
                {
                    StockMovementId =
                        x.StockMovementId,

                    ProductId =
                        x.ProductId,

                    ProductCode =
                        x.Product.ProductCode,

                    ProductName =
                        x.Product.ProductName,

                    UnitName =
                        x.Product.Unit.UnitName,

                    MovementDate =
                        x.MovementDate,

                    MovementType =
                        x.MovementType,

                    ReferenceNo =
                        x.ReferenceNo,

                    ReferenceId =
                        x.ReferenceId,

                    QuantityIn =
                        x.QuantityIn,

                    QuantityOut =
                        x.QuantityOut,

                    Balance =
                        x.Balance,

                    Remarks =
                        x.Remarks,

                    CreatedDate =
                        x.CreatedDate
                })
                .FirstOrDefaultAsync();

        if (movement == null)
        {
            return ServiceResult<StockMovementDto>.Fail(
                "Stock movement not found.");
        }

        return ServiceResult<StockMovementDto>.Ok(
            movement);
    }
}

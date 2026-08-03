using Microsoft.EntityFrameworkCore;
using StoreProERP.Data.Context;
using StoreProERP.Data.Entities;
using StoreProERP.Services.Common;
using StoreProERP.Services.DTOs;

namespace StoreProERP.Services.Products;

public class ProductService : IProductService
{
    private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

    public ProductService(
        IDbContextFactory<ApplicationDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<ServiceResult<List<ProductDto>>> GetAllAsync()
    {
        await using var context =
    await _contextFactory.CreateDbContextAsync();
        var products = await context.Products
            .Include(x => x.Category)
            .Include(x => x.Brand)
            .Include(x => x.Unit)
            .OrderBy(x => x.ProductName)
            .Select(x => new ProductDto
            {
                ProductId = x.ProductId,

                ProductCode = x.ProductCode,

                ProductName = x.ProductName,

                CategoryId = x.CategoryId,
                BrandId = x.BrandId,
                UnitId = x.UnitId,

                CategoryName = x.Category.CategoryName,
                BrandName = x.Brand.BrandName,
                UnitName = x.Unit.UnitName,

                Barcode = x.Barcode,

                PurchasePrice = x.PurchasePrice,

                SellingPrice = x.SellingPrice,

                OpeningStock = x.OpeningStock,

                CurrentStock = x.CurrentStock,

                ReorderLevel = x.ReorderLevel,

                Description = x.Description,

                ImagePath = x.ImagePath,

                IsActive = x.IsActive
            })
            .ToListAsync();

        return ServiceResult<List<ProductDto>>.Ok(products);
    }
    public async Task<ServiceResult<ProductDto>> GetByIdAsync(int productId)
    {
        await using var context =
    await _contextFactory.CreateDbContextAsync();
        var product = await context.Products
            .Include(x => x.Category)
            .Include(x => x.Brand)
            .Include(x => x.Unit)
            .Where(x => x.ProductId == productId)
            .Select(x => new ProductDto
            {
                ProductId = x.ProductId,

                ProductCode = x.ProductCode,

                ProductName = x.ProductName,

                CategoryId = x.CategoryId,

                BrandId = x.BrandId,

                UnitId = x.UnitId,

                CategoryName = x.Category.CategoryName,

                BrandName = x.Brand.BrandName,

                UnitName = x.Unit.UnitName,

                Barcode = x.Barcode,

                PurchasePrice = x.PurchasePrice,

                SellingPrice = x.SellingPrice,

                OpeningStock = x.OpeningStock,

                CurrentStock = x.CurrentStock,

                ReorderLevel = x.ReorderLevel,

                Description = x.Description,

                ImagePath = x.ImagePath,

                IsActive = x.IsActive
            })
            .FirstOrDefaultAsync();

        if (product == null)
            return ServiceResult<ProductDto>.Fail("Product not found.");

        return ServiceResult<ProductDto>.Ok(product);
    }
    public async Task<ServiceResult> AddAsync(ProductDto dto)
    {
        await using var context =
    await _contextFactory.CreateDbContextAsync();
        var validation = await ValidateProductAsync(dto);

        if (!validation.Success)
            return validation;

        var product = new Product
        {
            ProductCode = dto.ProductCode,

            ProductName = dto.ProductName,

            CategoryId = dto.CategoryId,

            BrandId = dto.BrandId,

            UnitId = dto.UnitId,

            Barcode = dto.Barcode,

            PurchasePrice = dto.PurchasePrice,

            SellingPrice = dto.SellingPrice,

            OpeningStock = dto.OpeningStock,

            CurrentStock = dto.OpeningStock,

            ReorderLevel = dto.ReorderLevel,

            Description = dto.Description,

            ImagePath = dto.ImagePath,

            IsActive = dto.IsActive
        };

        context.Products.Add(product);

        await context.SaveChangesAsync();

        return ServiceResult.Ok("Product saved successfully.");
    }

    public async Task<ServiceResult> UpdateAsync(ProductDto dto)
    {
        await using var context =
    await _contextFactory.CreateDbContextAsync();
        var validation = await ValidateProductAsync(dto);

        if (!validation.Success)
            return validation;

        var product = await context.Products
            .FirstOrDefaultAsync(x => x.ProductId == dto.ProductId);

        if (product == null)
            return ServiceResult.Fail("Product not found.");

        product.ProductName = dto.ProductName;

        product.CategoryId = dto.CategoryId;

        product.BrandId = dto.BrandId;

        product.UnitId = dto.UnitId;

        product.Barcode = dto.Barcode;

        product.PurchasePrice = dto.PurchasePrice;

        product.SellingPrice = dto.SellingPrice;

        product.ReorderLevel = dto.ReorderLevel;

        product.Description = dto.Description;

        product.ImagePath = dto.ImagePath;

        product.IsActive = dto.IsActive;

        // OpeningStock and CurrentStock intentionally not updated here.

        await context.SaveChangesAsync();

        return ServiceResult.Ok("Product updated successfully.");
    }

    public Task<ServiceResult> DeleteAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<bool> ExistsCodeAsync(string productCode)
    {
        await using var context =
    await _contextFactory.CreateDbContextAsync();
        string code = productCode.Trim().ToUpper();

        return await context.Products
            .AnyAsync(p => p.ProductCode.ToUpper() == code);
    }

    public async Task<bool> ExistsCodeAsync(string productCode, int excludeProductId)
    {
        await using var context =
    await _contextFactory.CreateDbContextAsync();
        string code = productCode.Trim().ToUpper();

        return await context.Products
            .AnyAsync(p =>
                p.ProductId != excludeProductId &&
                p.ProductCode.ToUpper() == code);
    }

    public async Task<List<LookupDto>> GetLookupAsync()
    {
        await using var context =
    await _contextFactory.CreateDbContextAsync();

        return await context.Products
            .AsNoTracking()
            .Where(p => p.IsActive)
            .OrderBy(p => p.ProductName)
            .Select(p => new LookupDto
            {
                Id = p.ProductId,
                Name = $"{p.ProductCode} - {p.ProductName}"
            })
            .ToListAsync();
    }

    public async Task<string> GenerateProductCodeAsync()
    {
        await using var context =
    await _contextFactory.CreateDbContextAsync();
        const string prefix = "PRD";

        var lastCode = await context.Products
            .AsNoTracking()
            .Where(p => p.ProductCode.StartsWith(prefix))
            .OrderByDescending(p => p.ProductCode)
            .Select(p => p.ProductCode)
            .FirstOrDefaultAsync();

        if (string.IsNullOrWhiteSpace(lastCode))
            return $"{prefix}000001";

        string numericPart = lastCode.Substring(prefix.Length);

        if (!int.TryParse(numericPart, out int number))
            return $"{prefix}000001";

        return $"{prefix}{(number + 1):D6}";
    }

    public async Task<string> GetNextProductCodeAsync()
    {
        return await GenerateProductCodeAsync();
    }
    public async Task<ServiceResult> DeactivateAsync(int productId)
    {
        await using var context =
    await _contextFactory.CreateDbContextAsync();

        var product = await context.Products
            .FirstOrDefaultAsync(x => x.ProductId == productId);

        if (product == null)
            return ServiceResult.Fail("Product not found.");

        product.IsActive = false;

        await context.SaveChangesAsync();

        return ServiceResult.Ok("Product deactivated successfully.");
    }

    private async Task<ServiceResult> ValidateProductAsync(ProductDto dto)
    {
        await using var context =
    await _contextFactory.CreateDbContextAsync();

        if (string.IsNullOrWhiteSpace(dto.ProductName))
            return ServiceResult.Fail("Product Name is required.");

        if (dto.CategoryId <= 0)
            return ServiceResult.Fail("Please select a Category.");

        if (dto.BrandId <= 0)
            return ServiceResult.Fail("Please select a Brand.");

        if (dto.UnitId <= 0)
            return ServiceResult.Fail("Please select a Unit.");

        if (dto.PurchasePrice < 0)
            return ServiceResult.Fail("Purchase Price cannot be negative.");

        if (dto.SellingPrice < 0)
            return ServiceResult.Fail("Selling Price cannot be negative.");

        if (dto.OpeningStock < 0)
            return ServiceResult.Fail("Opening Stock cannot be negative.");

        if (dto.ReorderLevel < 0)
            return ServiceResult.Fail("Reorder Level cannot be negative.");

        bool exists = await context.Products.AnyAsync(x =>
            x.ProductName == dto.ProductName &&
            x.ProductId != dto.ProductId);

        if (exists)
            return ServiceResult.Fail("Product Name already exists.");

        return ServiceResult.Ok();
    }

    public async Task<ServiceResult<List<ProductDto>>> GetActiveAsync()
    {
        await using var context =
    await _contextFactory.CreateDbContextAsync();
        var products = await context.Products
            .Include(x => x.Category)
            .Include(x => x.Brand)
            .Include(x => x.Unit)
            .Where(x => x.IsActive)
            .OrderBy(x => x.ProductName)
            .Select(x => new ProductDto
            {
                ProductId = x.ProductId,

                ProductCode = x.ProductCode,

                ProductName = x.ProductName,

                CategoryId = x.CategoryId,

                CategoryName = x.Category.CategoryName,

                BrandId = x.BrandId,

                BrandName = x.Brand.BrandName,

                UnitId = x.UnitId,

                UnitName = x.Unit.UnitName,

                Barcode = x.Barcode,

                PurchasePrice = x.PurchasePrice,

                SellingPrice = x.SellingPrice,

                OpeningStock = x.OpeningStock,

                CurrentStock = x.CurrentStock,

                ReorderLevel = x.ReorderLevel,

                Description = x.Description,

                ImagePath = x.ImagePath,

                IsActive = x.IsActive
            })
            .ToListAsync();

        return ServiceResult<List<ProductDto>>.Ok(products);
    }

}
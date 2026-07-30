using Microsoft.EntityFrameworkCore;
using StoreProERP.Data.Context;
using StoreProERP.Data.Entities;
using StoreProERP.Services.Common;
using StoreProERP.Services.DTOs;

namespace StoreProERP.Services.Products;

public class ProductService : IProductService
{
    private readonly ApplicationDbContext _context;

    public ProductService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ServiceResult<List<ProductDto>>> GetAllAsync()
    {
        var products = await _context.Products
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
        var product = await _context.Products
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
        if (!await _context.Categories.AnyAsync(c =>
            c.CategoryId == dto.CategoryId &&
            c.IsActive))
        {
            return ServiceResult.Fail("Please select a valid active category.");
        }

        var code = await GenerateProductCodeAsync();

        var product = new Product
        {
            ProductCode = code,

            ProductName = dto.ProductName.Trim(),

            CategoryId = dto.CategoryId,

            Barcode = dto.Barcode?.Trim(),

            PurchasePrice = dto.PurchasePrice,

            SellingPrice = dto.SellingPrice,

            ReorderLevel = dto.ReorderLevel,

            CurrentStock = 0,

            IsActive = dto.IsActive,

            CreatedDate = DateTime.Now,
            ImagePath = dto.ImagePath
        };

        _context.Products.Add(product);

        await _context.SaveChangesAsync();

        return ServiceResult.Ok("Product added successfully.");
    }

    public async Task<ServiceResult> UpdateAsync(ProductDto dto)
    {
        var product = await _context.Products
            .FirstOrDefaultAsync(p => p.ProductId == dto.ProductId);

        if (product == null)
            return ServiceResult.Fail("Product not found.");

        if (!await _context.Categories.AnyAsync(c =>
            c.CategoryId == dto.CategoryId &&
            c.IsActive))
        {
            return ServiceResult.Fail("Please select a valid active category.");
        }

        if (await ExistsCodeAsync(dto.ProductCode, dto.ProductId))
        {
            return ServiceResult.Fail("Another product already uses this product code.");
        }

        product.ProductName = dto.ProductName.Trim();

        product.CategoryId = dto.CategoryId;

        product.Barcode = dto.Barcode?.Trim();

        product.PurchasePrice = dto.PurchasePrice;

        product.SellingPrice = dto.SellingPrice;

        product.ReorderLevel = dto.ReorderLevel;

        product.IsActive = dto.IsActive;

        product.ModifiedDate = DateTime.Now;

        product.ImagePath = dto.ImagePath;

        await _context.SaveChangesAsync();

        return ServiceResult.Ok("Product updated successfully.");
    }

    public Task<ServiceResult> DeleteAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<bool> ExistsCodeAsync(string productCode)
    {
        string code = productCode.Trim().ToUpper();

        return await _context.Products
            .AnyAsync(p => p.ProductCode.ToUpper() == code);
    }

    public async Task<bool> ExistsCodeAsync(string productCode, int excludeProductId)
    {
        string code = productCode.Trim().ToUpper();

        return await _context.Products
            .AnyAsync(p =>
                p.ProductId != excludeProductId &&
                p.ProductCode.ToUpper() == code);
    }

    public async Task<List<LookupDto>> GetLookupAsync()
    {
        return await _context.Products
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

    private async Task<string> GenerateProductCodeAsync()
    {
        const string prefix = "PRD";

        var lastCode = await _context.Products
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
        var product = await _context.Products
            .FirstOrDefaultAsync(p => p.ProductId == productId);

        if (product == null)
            return ServiceResult.Fail("Product not found.");

        if (!product.IsActive)
            return ServiceResult.Fail("Product is already inactive.");

        product.IsActive = false;
        product.ModifiedDate = DateTime.Now;

        await _context.SaveChangesAsync();

        return ServiceResult.Ok("Product deactivated successfully.");
    }



}
using StoreProERP.Services.Common;
using StoreProERP.Services.DTOs;

namespace StoreProERP.Services.Products;

public interface IProductService
    : ICrudService<ProductDto, int>
{
    Task<bool> ExistsCodeAsync(string productCode);

    Task<bool> ExistsCodeAsync(string productCode, int excludeProductId);

    Task<List<LookupDto>> GetLookupAsync();

    Task<string> GetNextProductCodeAsync();

    Task<ServiceResult> DeactivateAsync(int productId);
    Task<string> GenerateProductCodeAsync();

    Task<ServiceResult<List<ProductDto>>> GetActiveAsync();  
}
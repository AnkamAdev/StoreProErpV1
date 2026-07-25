using StoreProERP.Services.Common;
using StoreProERP.Services.DTOs.Categories;

namespace StoreProERP.Services.Categories;

public interface ICategoryService
    : ICrudService<CategoryDto, int>
{
    Task<bool> ExistsAsync(string categoryName);
    Task<bool> ExistsAsync(string categoryName, int excludeCategoryId);
    Task<List<LookupDto>> GetLookupAsync();
    Task<ServiceResult> DeactivateAsync(int categoryId);
}
using StoreProERP.Services.Common;
using StoreProERP.Services.DTOs.Categories;

namespace StoreProERP.Services.Categories;

public interface ICategoryService
    : ICrudService<CategoryDto, int>
{
    Task<bool> ExistsAsync(string categoryName);

    Task<List<LookupDto>> GetLookupAsync();
}
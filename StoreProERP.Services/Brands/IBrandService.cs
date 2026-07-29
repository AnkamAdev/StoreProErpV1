using StoreProERP.Services.Common;
using StoreProERP.Services.DTOs;

namespace StoreProERP.Services.Brands;

public interface IBrandService
{
    Task<ServiceResult<List<BrandDto>>> GetAllAsync();

    Task<ServiceResult<BrandDto>> GetByIdAsync(int brandId);

    Task<ServiceResult> AddAsync(BrandDto dto);

    Task<ServiceResult> UpdateAsync(BrandDto dto);

    Task<ServiceResult> DeactivateAsync(int brandId);

    Task<ServiceResult<string>> GenerateBrandCodeAsync();
}
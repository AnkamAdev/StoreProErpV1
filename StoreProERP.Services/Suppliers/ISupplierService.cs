using StoreProERP.Services.Common;
using StoreProERP.Services.DTOs;

namespace StoreProERP.Services.Interfaces;

public interface ISupplierService
{
    Task<ServiceResult<List<SupplierDto>>> GetAllAsync();

    Task<ServiceResult<SupplierDto>> GetByIdAsync(int supplierId);

    Task<ServiceResult> AddAsync(SupplierDto dto);

    Task<ServiceResult> UpdateAsync(SupplierDto dto);

    Task<ServiceResult> DeactivateAsync(int supplierId);

    Task<ServiceResult<string>> GenerateSupplierCodeAsync();

    Task<ServiceResult<List<SupplierDto>>> GetActiveAsync();
}
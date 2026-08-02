using StoreProERP.Services.Common;
using StoreProERP.Services.DTOs;

namespace StoreProERP.Services.Interfaces;

public interface IPurchaseService
{
    Task<ServiceResult<List<PurchaseDto>>> GetAllAsync();

    Task<ServiceResult<PurchaseDto>> GetByIdAsync(int purchaseId);

    Task<ServiceResult> AddAsync(PurchaseDto dto);

    Task<ServiceResult> CancelAsync(int purchaseId);

    Task<ServiceResult<string>> GeneratePurchaseNumberAsync();

    Task<ServiceResult<List<PurchaseDto>>> SearchAsync(
    string? purchaseNo,
    int? supplierId,
    DateTime? fromDate,
    DateTime? toDate,
    bool includeCancelled);

    Task<ServiceResult> CancelPurchaseAsync(int purchaseId);

}

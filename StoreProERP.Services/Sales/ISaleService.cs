using StoreProERP.Services.Common;
using StoreProERP.Services.DTOs;

namespace StoreProERP.Services.Sales;
public interface ISaleService
{
    Task<ServiceResult<string>> GenerateSaleNumberAsync();

    Task<ServiceResult<int>> AddAsync(SaleDto dto);

    Task<ServiceResult<SaleDto>> GetByIdAsync(int saleId);
    Task<ServiceResult<List<SaleDto>>> GetAllAsync();

    Task<ServiceResult<List<SaleDto>>> SearchAsync(
        SaleSearchDto search);

    Task<ServiceResult> CancelSaleAsync(int saleId);

    Task<ServiceResult<InvoiceDto>> GetInvoiceAsync(int saleId);
}

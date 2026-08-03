using StoreProERP.Services.Common;

public interface ISaleService
{
    Task<ServiceResult<string>> GenerateSaleNumberAsync();

    Task<ServiceResult> AddAsync(SaleDto dto);

    Task<ServiceResult<SaleDto>> GetByIdAsync(int saleId);
    Task<ServiceResult<List<SaleDto>>> GetAllAsync();

    Task<ServiceResult<List<SaleDto>>> SearchAsync(
        SaleSearchDto search);

    Task<ServiceResult> CancelSaleAsync(int saleId);
}

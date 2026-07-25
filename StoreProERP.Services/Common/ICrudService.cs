using StoreProERP.Services.Common;

namespace StoreProERP.Services.Common;

public interface ICrudService<TDto, TKey>
    where TDto : class
{
    Task<ServiceResult<List<TDto>>> GetAllAsync();

    Task<ServiceResult<TDto>> GetByIdAsync(TKey id);

    Task<ServiceResult> AddAsync(TDto dto);

    Task<ServiceResult> UpdateAsync(TDto dto);

    Task<ServiceResult> DeleteAsync(TKey id);
}
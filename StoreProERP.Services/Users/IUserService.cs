using StoreProERP.Services.Common;
using StoreProERP.Services.DTOs.Users;

namespace StoreProERP.Services.Users;

public interface IUserService
{
    Task<ServiceResult<List<UserDto>>> GetAllAsync();

    Task<ServiceResult<UserEditDto>> GetByIdAsync(int userId);

    Task<bool> ExistsAsync(string userName);

    Task<bool> ExistsAsync(
        string userName,
        int excludeUserId);

    Task<ServiceResult> AddAsync(UserEditDto dto);

    Task<ServiceResult> UpdateAsync(UserEditDto dto);

    Task<ServiceResult> DeactivateAsync(int userId);
}
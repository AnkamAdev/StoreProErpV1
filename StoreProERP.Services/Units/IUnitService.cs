using StoreProERP.Services.Common;
using StoreProERP.Services.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoreProERP.Services.Interfaces;

public interface IUnitService
{
    Task<ServiceResult<List<UnitDto>>> GetAllAsync();

    Task<ServiceResult<UnitDto>> GetByIdAsync(int unitId);

    Task<ServiceResult> AddAsync(UnitDto dto);

    Task<ServiceResult> UpdateAsync(UnitDto dto);

    Task<ServiceResult> DeactivateAsync(int unitId);

    Task<ServiceResult<string>> GenerateUnitCodeAsync();
}

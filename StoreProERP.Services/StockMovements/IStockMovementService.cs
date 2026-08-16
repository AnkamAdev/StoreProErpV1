using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using StoreProERP.Services.Common;
using StoreProERP.Services.DTOs;

namespace StoreProERP.Services.Interfaces;

public interface IStockMovementService
{
    Task<ServiceResult<List<StockMovementDto>>> GetAllAsync();

    Task<ServiceResult<List<StockMovementDto>>> SearchAsync(
        StockMovementSearchDto search);

    Task<ServiceResult<StockMovementDto>> GetByIdAsync(
        int stockMovementId);

}
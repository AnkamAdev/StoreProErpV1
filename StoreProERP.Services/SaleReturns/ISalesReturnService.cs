using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using StoreProERP.Services.Common;
using StoreProERP.Services.DTOs;

namespace StoreProERP.Services.Interfaces;

public interface ISalesReturnService
{
    Task<ServiceResult<string>> GenerateReturnNumberAsync();

    Task<ServiceResult<SalesReturnDto>>
        GetSaleForReturnAsync(int saleId);

    Task<ServiceResult<int>>
        AddAsync(SalesReturnDto dto);

    Task<ServiceResult<SalesReturnDto>>
        GetByIdAsync(int salesReturnId);

    Task<ServiceResult<List<SalesReturnDto>>>
        GetAllAsync();
}
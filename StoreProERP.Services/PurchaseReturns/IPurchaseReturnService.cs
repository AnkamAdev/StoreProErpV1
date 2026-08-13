using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using StoreProERP.Services.Common;
using StoreProERP.Services.DTOs;

namespace StoreProERP.Services.Interfaces;

public interface IPurchaseReturnService
{
    Task<ServiceResult<string>>
        GenerateReturnNumberAsync();

    Task<ServiceResult<PurchaseReturnDto>>
        GetPurchaseForReturnAsync(int purchaseId);

    Task<ServiceResult<int>>
        AddAsync(PurchaseReturnDto dto);

    Task<ServiceResult<PurchaseReturnDto>>
        GetByIdAsync(int purchaseReturnId);

    Task<ServiceResult<List<PurchaseReturnDto>>
        > GetAllAsync();
}
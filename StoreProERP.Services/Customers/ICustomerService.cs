using StoreProERP.Services.Common;
using StoreProERP.Services.DTOs;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoreProERP.Services.Customers;

public interface ICustomerService
{
    // Retrieve all customers
    Task<ServiceResult<List<CustomerDto>>> GetAllAsync();

    // Retrieve a customer by primary key
    Task<ServiceResult<CustomerDto>> GetByIdAsync(int customerId);

    // Create a new customer
    Task<ServiceResult> AddAsync(CustomerDto dto);

    // Update an existing customer
    Task<ServiceResult> UpdateAsync(CustomerDto dto);

    // Soft delete (Deactivate)
    Task<ServiceResult> DeactivateAsync(int customerId);

    // Lookup for ComboBoxes (Sales, etc.)
    Task<List<LookupDto>> GetLookupAsync();

    // Customer code generation
    Task<string> GetNextCustomerCodeAsync();

    // Duplicate code validation
    Task<bool> ExistsCodeAsync(string customerCode);

    Task<bool> ExistsCodeAsync(
        string customerCode,
        int excludeCustomerId);

    Task<ServiceResult<List<CustomerDto>>> GetActiveAsync();
}
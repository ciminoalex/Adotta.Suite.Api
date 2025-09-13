using ADOTTA.Backend.Shared.DTOs.Common;
using ADOTTA.Backend.Shared.DTOs.Customers;

namespace ADOTTA.Backend.Core.Interfaces;

public interface ICustomerService
{
    Task<PagedResult<CustomerDto>> GetCustomersAsync(PagedQuery query);
    Task<CustomerDto?> GetCustomerByIdAsync(int id);
    Task<CustomerDto> CreateCustomerAsync(CreateCustomerDto dto);
    Task<CustomerDto> UpdateCustomerAsync(UpdateCustomerDto dto);
    Task<bool> DeleteCustomerAsync(int id);
    Task<IEnumerable<CustomerDto>> SearchCustomersAsync(CustomerSearchDto searchDto);
    Task<CustomerDto?> GetCustomerByEmailAsync(string email);
    Task<CustomerDto?> GetCustomerByVatNumberAsync(string vatNumber);
    Task<bool> ExistsCustomerByEmailAsync(string email);
    Task<bool> ExistsCustomerByVatNumberAsync(string vatNumber);
    Task<IEnumerable<CustomerDto>> GetCustomersByCompanyAsync(string companyName);
}

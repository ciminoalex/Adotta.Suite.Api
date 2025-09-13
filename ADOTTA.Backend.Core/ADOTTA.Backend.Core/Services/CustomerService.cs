using ADOTTA.Backend.Core.Interfaces;
using ADOTTA.Backend.Core.Models;
using ADOTTA.Backend.Shared.DTOs.Customers;
using ADOTTA.Backend.Shared.DTOs.Common;
using ADOTTA.Backend.Shared.Exceptions;
using AutoMapper;

namespace ADOTTA.Backend.Core.Services;

public class CustomerService : ICustomerService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CustomerService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<PagedResult<CustomerDto>> GetCustomersAsync(PagedQuery query)
    {
        var customers = await _unitOfWork.Customers.GetAllAsync();
        var customerDtos = _mapper.Map<IEnumerable<CustomerDto>>(customers);
        
        return new PagedResult<CustomerDto>(
            customerDtos.ToList(),
            customerDtos.Count(),
            query.PageNumber,
            query.PageSize
        );
    }

    public async Task<CustomerDto?> GetCustomerByIdAsync(int id)
    {
        var customer = await _unitOfWork.Customers.GetByIdAsync(id);
        return customer != null ? _mapper.Map<CustomerDto>(customer) : null;
    }

    public async Task<CustomerDto> CreateCustomerAsync(CreateCustomerDto dto)
    {
        var customer = _mapper.Map<Customer>(dto);
        customer.CreatedAt = DateTime.UtcNow;
        
        var createdCustomer = await _unitOfWork.Customers.AddAsync(customer);
        return _mapper.Map<CustomerDto>(createdCustomer);
    }

    public async Task<CustomerDto> UpdateCustomerAsync(UpdateCustomerDto dto)
    {
        var customer = _mapper.Map<Customer>(dto);
        customer.UpdatedAt = DateTime.UtcNow;
        
        await _unitOfWork.Customers.UpdateAsync(customer);
        return _mapper.Map<CustomerDto>(customer);
    }

    public async Task<bool> DeleteCustomerAsync(int id)
    {
        await _unitOfWork.Customers.DeleteByIdAsync(id);
        return true;
    }

    public async Task<IEnumerable<CustomerDto>> SearchCustomersAsync(CustomerSearchDto searchDto)
    {
        var customers = await _unitOfWork.Customers.SearchAsync(searchDto.SearchTerm);
        return _mapper.Map<IEnumerable<CustomerDto>>(customers);
    }

    public async Task<CustomerDto?> GetCustomerByEmailAsync(string email)
    {
        var customer = await _unitOfWork.Customers.GetByEmailAsync(email);
        return customer != null ? _mapper.Map<CustomerDto>(customer) : null;
    }

    public async Task<CustomerDto?> GetCustomerByVatNumberAsync(string vatNumber)
    {
        var customers = await _unitOfWork.Customers.GetAllAsync();
        var customer = customers.FirstOrDefault(c => c.VatNumber == vatNumber);
        return customer != null ? _mapper.Map<CustomerDto>(customer) : null;
    }

    public async Task<bool> ExistsCustomerByEmailAsync(string email)
    {
        var customer = await _unitOfWork.Customers.GetByEmailAsync(email);
        return customer != null;
    }

    public async Task<bool> ExistsCustomerByVatNumberAsync(string vatNumber)
    {
        var customers = await _unitOfWork.Customers.GetAllAsync();
        return customers.Any(c => c.VatNumber == vatNumber);
    }

    public async Task<IEnumerable<CustomerDto>> GetCustomersByCompanyAsync(string companyName)
    {
        var customers = await _unitOfWork.Customers.GetAllAsync();
        var filteredCustomers = customers.Where(c => c.CompanyName.Contains(companyName, StringComparison.OrdinalIgnoreCase));
        return _mapper.Map<IEnumerable<CustomerDto>>(filteredCustomers);
    }
}

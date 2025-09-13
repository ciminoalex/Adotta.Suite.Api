using ADOTTA.Backend.Core.Interfaces;
using ADOTTA.Backend.Shared.DTOs.Common;
using ADOTTA.Backend.Shared.DTOs.Customers;
using ADOTTA.Backend.Shared.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ADOTTA.Backend.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CustomersController : ControllerBase
{
    private readonly ICustomerService _customerService;
    private readonly ILogger<CustomersController> _logger;

    public CustomersController(ICustomerService customerService, ILogger<CustomersController> logger)
    {
        _customerService = customerService;
        _logger = logger;
    }

    /// <summary>
    /// Get all customers with pagination and filtering
    /// </summary>
    /// <param name="query">Pagination and search parameters</param>
    /// <returns>Paginated list of customers</returns>
    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<CustomerDto>>>> GetCustomers([FromQuery] PagedQuery query)
    {
        try
        {
            var result = await _customerService.GetCustomersAsync(query);
            return Ok(ApiResponse<PagedResult<CustomerDto>>.SuccessResult(result, "Customers retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving customers");
            return StatusCode(500, ApiResponse<PagedResult<CustomerDto>>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Get customer by ID
    /// </summary>
    /// <param name="id">Customer ID</param>
    /// <returns>Customer details</returns>
    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<CustomerDto>>> GetCustomer(int id)
    {
        try
        {
            var customer = await _customerService.GetCustomerByIdAsync(id);
            if (customer == null)
            {
                return NotFound(ApiResponse<CustomerDto>.ErrorResult("Customer not found"));
            }

            return Ok(ApiResponse<CustomerDto>.SuccessResult(customer, "Customer retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving customer with ID: {CustomerId}", id);
            return StatusCode(500, ApiResponse<CustomerDto>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Create a new customer
    /// </summary>
    /// <param name="dto">Customer creation data</param>
    /// <returns>Created customer</returns>
    [HttpPost]
    public async Task<ActionResult<ApiResponse<CustomerDto>>> CreateCustomer([FromBody] CreateCustomerDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<CustomerDto>.ErrorResult("Invalid request data",
                    ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
            }

            var customer = await _customerService.CreateCustomerAsync(dto);
            return CreatedAtAction(nameof(GetCustomer), new { id = customer.Id },
                ApiResponse<CustomerDto>.SuccessResult(customer, "Customer created successfully"));
        }
        catch (ConflictException ex)
        {
            _logger.LogWarning("Customer creation failed: {Reason}", ex.Message);
            return Conflict(ApiResponse<CustomerDto>.ErrorResult(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating customer");
            return StatusCode(500, ApiResponse<CustomerDto>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Update an existing customer
    /// </summary>
    /// <param name="id">Customer ID</param>
    /// <param name="dto">Customer update data</param>
    /// <returns>Updated customer</returns>
    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<CustomerDto>>> UpdateCustomer(int id, [FromBody] UpdateCustomerDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<CustomerDto>.ErrorResult("Invalid request data",
                    ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
            }

            if (id != dto.Id)
            {
                return BadRequest(ApiResponse<CustomerDto>.ErrorResult("ID mismatch"));
            }

            var customer = await _customerService.UpdateCustomerAsync(dto);
            return Ok(ApiResponse<CustomerDto>.SuccessResult(customer, "Customer updated successfully"));
        }
        catch (NotFoundException ex)
        {
            _logger.LogWarning("Customer update failed: {Reason}", ex.Message);
            return NotFound(ApiResponse<CustomerDto>.ErrorResult(ex.Message));
        }
        catch (ConflictException ex)
        {
            _logger.LogWarning("Customer update failed: {Reason}", ex.Message);
            return Conflict(ApiResponse<CustomerDto>.ErrorResult(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating customer with ID: {CustomerId}", id);
            return StatusCode(500, ApiResponse<CustomerDto>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Delete a customer
    /// </summary>
    /// <param name="id">Customer ID</param>
    /// <returns>Success status</returns>
    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse>> DeleteCustomer(int id)
    {
        try
        {
            var success = await _customerService.DeleteCustomerAsync(id);
            if (success)
            {
                return Ok(ApiResponse.SuccessResult("Customer deleted successfully"));
            }
            else
            {
                return NotFound(ApiResponse.ErrorResult("Customer not found"));
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting customer with ID: {CustomerId}", id);
            return StatusCode(500, ApiResponse.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Search customers
    /// </summary>
    /// <param name="searchDto">Search criteria</param>
    /// <returns>List of matching customers</returns>
    [HttpPost("search")]
    public async Task<ActionResult<ApiResponse<IEnumerable<CustomerDto>>>> SearchCustomers([FromBody] CustomerSearchDto searchDto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<IEnumerable<CustomerDto>>.ErrorResult("Invalid request data",
                    ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
            }

            var customers = await _customerService.SearchCustomersAsync(searchDto);
            return Ok(ApiResponse<IEnumerable<CustomerDto>>.SuccessResult(customers, "Customers retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching customers");
            return StatusCode(500, ApiResponse<IEnumerable<CustomerDto>>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Get customer by email
    /// </summary>
    /// <param name="email">Customer email</param>
    /// <returns>Customer details</returns>
    [HttpGet("by-email/{email}")]
    public async Task<ActionResult<ApiResponse<CustomerDto>>> GetCustomerByEmail(string email)
    {
        try
        {
            var customer = await _customerService.GetCustomerByEmailAsync(email);
            if (customer == null)
            {
                return NotFound(ApiResponse<CustomerDto>.ErrorResult("Customer not found"));
            }

            return Ok(ApiResponse<CustomerDto>.SuccessResult(customer, "Customer retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving customer with email: {Email}", email);
            return StatusCode(500, ApiResponse<CustomerDto>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Get customer by VAT number
    /// </summary>
    /// <param name="vatNumber">Customer VAT number</param>
    /// <returns>Customer details</returns>
    [HttpGet("by-vat/{vatNumber}")]
    public async Task<ActionResult<ApiResponse<CustomerDto>>> GetCustomerByVatNumber(string vatNumber)
    {
        try
        {
            var customer = await _customerService.GetCustomerByVatNumberAsync(vatNumber);
            if (customer == null)
            {
                return NotFound(ApiResponse<CustomerDto>.ErrorResult("Customer not found"));
            }

            return Ok(ApiResponse<CustomerDto>.SuccessResult(customer, "Customer retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving customer with VAT number: {VatNumber}", vatNumber);
            return StatusCode(500, ApiResponse<CustomerDto>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Get customers by company name
    /// </summary>
    /// <param name="companyName">Company name</param>
    /// <returns>List of customers for the company</returns>
    [HttpGet("by-company/{companyName}")]
    public async Task<ActionResult<ApiResponse<IEnumerable<CustomerDto>>>> GetCustomersByCompany(string companyName)
    {
        try
        {
            var customers = await _customerService.GetCustomersByCompanyAsync(companyName);
            return Ok(ApiResponse<IEnumerable<CustomerDto>>.SuccessResult(customers, "Customers retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving customers for company: {CompanyName}", companyName);
            return StatusCode(500, ApiResponse<IEnumerable<CustomerDto>>.ErrorResult("An unexpected error occurred"));
        }
    }
}

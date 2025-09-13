using ADOTTA.Backend.Core.Interfaces;
using ADOTTA.Backend.Shared.DTOs.Common;
using ADOTTA.Backend.Shared.DTOs.Orders;
using ADOTTA.Backend.Shared.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ADOTTA.Backend.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(IOrderService orderService, ILogger<OrdersController> logger)
    {
        _orderService = orderService;
        _logger = logger;
    }

    /// <summary>
    /// Get all orders with pagination and filtering
    /// </summary>
    /// <param name="query">Pagination and search parameters</param>
    /// <returns>Paginated list of orders</returns>
    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<OrderDto>>>> GetOrders([FromQuery] PagedQuery query)
    {
        try
        {
            var result = await _orderService.GetOrdersAsync(query);
            return Ok(ApiResponse<PagedResult<OrderDto>>.SuccessResult(result, "Orders retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving orders");
            return StatusCode(500, ApiResponse<PagedResult<OrderDto>>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Get order by ID
    /// </summary>
    /// <param name="id">Order ID</param>
    /// <returns>Order details</returns>
    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<OrderDto>>> GetOrder(int id)
    {
        try
        {
            var order = await _orderService.GetOrderByIdAsync(id);
            if (order == null)
            {
                return NotFound(ApiResponse<OrderDto>.ErrorResult("Order not found"));
            }

            return Ok(ApiResponse<OrderDto>.SuccessResult(order, "Order retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving order with ID: {OrderId}", id);
            return StatusCode(500, ApiResponse<OrderDto>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Create a new order
    /// </summary>
    /// <param name="dto">Order creation data</param>
    /// <returns>Created order</returns>
    [HttpPost]
    public async Task<ActionResult<ApiResponse<OrderDto>>> CreateOrder([FromBody] CreateOrderDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<OrderDto>.ErrorResult("Invalid request data",
                    ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
            }

            var order = await _orderService.CreateOrderAsync(dto);
            return CreatedAtAction(nameof(GetOrder), new { id = order.Id },
                ApiResponse<OrderDto>.SuccessResult(order, "Order created successfully"));
        }
        catch (ConflictException ex)
        {
            _logger.LogWarning("Order creation failed: {Reason}", ex.Message);
            return Conflict(ApiResponse<OrderDto>.ErrorResult(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating order");
            return StatusCode(500, ApiResponse<OrderDto>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Update an existing order
    /// </summary>
    /// <param name="id">Order ID</param>
    /// <param name="dto">Order update data</param>
    /// <returns>Updated order</returns>
    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<OrderDto>>> UpdateOrder(int id, [FromBody] UpdateOrderDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<OrderDto>.ErrorResult("Invalid request data",
                    ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
            }

            if (id != dto.Id)
            {
                return BadRequest(ApiResponse<OrderDto>.ErrorResult("ID mismatch"));
            }

            var order = await _orderService.UpdateOrderAsync(dto);
            return Ok(ApiResponse<OrderDto>.SuccessResult(order, "Order updated successfully"));
        }
        catch (NotFoundException ex)
        {
            _logger.LogWarning("Order update failed: {Reason}", ex.Message);
            return NotFound(ApiResponse<OrderDto>.ErrorResult(ex.Message));
        }
        catch (ConflictException ex)
        {
            _logger.LogWarning("Order update failed: {Reason}", ex.Message);
            return Conflict(ApiResponse<OrderDto>.ErrorResult(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating order with ID: {OrderId}", id);
            return StatusCode(500, ApiResponse<OrderDto>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Delete an order
    /// </summary>
    /// <param name="id">Order ID</param>
    /// <returns>Success status</returns>
    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse>> DeleteOrder(int id)
    {
        try
        {
            var success = await _orderService.DeleteOrderAsync(id);
            if (success)
            {
                return Ok(ApiResponse.SuccessResult("Order deleted successfully"));
            }
            else
            {
                return NotFound(ApiResponse.ErrorResult("Order not found"));
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting order with ID: {OrderId}", id);
            return StatusCode(500, ApiResponse.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Get orders by status
    /// </summary>
    /// <param name="status">Order status</param>
    /// <returns>List of orders with the specified status</returns>
    [HttpGet("by-status/{status}")]
    public async Task<ActionResult<ApiResponse<IEnumerable<OrderDto>>>> GetOrdersByStatus(string status)
    {
        try
        {
            var orders = await _orderService.GetOrdersByStatusAsync(status);
            return Ok(ApiResponse<IEnumerable<OrderDto>>.SuccessResult(orders, "Orders retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving orders with status: {Status}", status);
            return StatusCode(500, ApiResponse<IEnumerable<OrderDto>>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Get orders by project
    /// </summary>
    /// <param name="projectId">Project ID</param>
    /// <returns>List of orders for the project</returns>
    [HttpGet("by-project/{projectId}")]
    public async Task<ActionResult<ApiResponse<IEnumerable<OrderDto>>>> GetOrdersByProject(int projectId)
    {
        try
        {
            var orders = await _orderService.GetOrdersByProjectAsync(projectId);
            return Ok(ApiResponse<IEnumerable<OrderDto>>.SuccessResult(orders, "Orders retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving orders for project ID: {ProjectId}", projectId);
            return StatusCode(500, ApiResponse<IEnumerable<OrderDto>>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Get orders by customer
    /// </summary>
    /// <param name="customerId">Customer ID</param>
    /// <returns>List of orders for the customer</returns>
    [HttpGet("by-customer/{customerId}")]
    public async Task<ActionResult<ApiResponse<IEnumerable<OrderDto>>>> GetOrdersByCustomer(int customerId)
    {
        try
        {
            var orders = await _orderService.GetOrdersByCustomerAsync(customerId);
            return Ok(ApiResponse<IEnumerable<OrderDto>>.SuccessResult(orders, "Orders retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving orders for customer ID: {CustomerId}", customerId);
            return StatusCode(500, ApiResponse<IEnumerable<OrderDto>>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Search orders
    /// </summary>
    /// <param name="searchDto">Search criteria</param>
    /// <returns>List of matching orders</returns>
    [HttpPost("search")]
    public async Task<ActionResult<ApiResponse<IEnumerable<OrderDto>>>> SearchOrders([FromBody] OrderSearchDto searchDto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<IEnumerable<OrderDto>>.ErrorResult("Invalid request data",
                    ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
            }

            var orders = await _orderService.SearchOrdersAsync(searchDto);
            return Ok(ApiResponse<IEnumerable<OrderDto>>.SuccessResult(orders, "Orders retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching orders");
            return StatusCode(500, ApiResponse<IEnumerable<OrderDto>>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Get order by number
    /// </summary>
    /// <param name="orderNumber">Order number</param>
    /// <returns>Order details</returns>
    [HttpGet("by-number/{orderNumber}")]
    public async Task<ActionResult<ApiResponse<OrderDto>>> GetOrderByNumber(string orderNumber)
    {
        try
        {
            var order = await _orderService.GetOrderByNumberAsync(orderNumber);
            if (order == null)
            {
                return NotFound(ApiResponse<OrderDto>.ErrorResult("Order not found"));
            }

            return Ok(ApiResponse<OrderDto>.SuccessResult(order, "Order retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving order with number: {OrderNumber}", orderNumber);
            return StatusCode(500, ApiResponse<OrderDto>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Update order status
    /// </summary>
    /// <param name="dto">Status update data</param>
    /// <returns>Success status</returns>
    [HttpPut("update-status")]
    public async Task<ActionResult<ApiResponse>> UpdateOrderStatus([FromBody] OrderStatusDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse.ErrorResult("Invalid request data",
                    ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
            }

            var success = await _orderService.UpdateOrderStatusAsync(dto);
            if (success)
            {
                return Ok(ApiResponse.SuccessResult("Order status updated successfully"));
            }
            else
            {
                return NotFound(ApiResponse.ErrorResult("Order not found"));
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating order status for ID: {OrderId}", dto.Id);
            return StatusCode(500, ApiResponse.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Calculate order total
    /// </summary>
    /// <param name="id">Order ID</param>
    /// <returns>Order total</returns>
    [HttpGet("{id}/total")]
    public async Task<ActionResult<ApiResponse<decimal>>> CalculateOrderTotal(int id)
    {
        try
        {
            var total = await _orderService.CalculateOrderTotalAsync(id);
            return Ok(ApiResponse<decimal>.SuccessResult(total, "Order total calculated successfully"));
        }
        catch (NotFoundException ex)
        {
            _logger.LogWarning("Order total calculation failed: {Reason}", ex.Message);
            return NotFound(ApiResponse<decimal>.ErrorResult(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calculating order total for ID: {OrderId}", id);
            return StatusCode(500, ApiResponse<decimal>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Get orders by date range
    /// </summary>
    /// <param name="startDate">Start date</param>
    /// <param name="endDate">End date</param>
    /// <returns>List of orders in the date range</returns>
    [HttpGet("by-date-range")]
    public async Task<ActionResult<ApiResponse<IEnumerable<OrderDto>>>> GetOrdersByDateRange(
        [FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
    {
        try
        {
            var orders = await _orderService.GetOrdersByDateRangeAsync(startDate, endDate);
            return Ok(ApiResponse<IEnumerable<OrderDto>>.SuccessResult(orders, "Orders retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving orders for date range: {StartDate} - {EndDate}", startDate, endDate);
            return StatusCode(500, ApiResponse<IEnumerable<OrderDto>>.ErrorResult("An unexpected error occurred"));
        }
    }
}

using ADOTTA.Backend.Shared.DTOs.Common;
using ADOTTA.Backend.Shared.DTOs.Orders;

namespace ADOTTA.Backend.Core.Interfaces;

public interface IOrderService
{
    Task<PagedResult<OrderDto>> GetOrdersAsync(PagedQuery query);
    Task<OrderDto?> GetOrderByIdAsync(int id);
    Task<OrderDto> CreateOrderAsync(CreateOrderDto dto);
    Task<OrderDto> UpdateOrderAsync(UpdateOrderDto dto);
    Task<bool> DeleteOrderAsync(int id);
    Task<IEnumerable<OrderDto>> GetOrdersByStatusAsync(string status);
    Task<IEnumerable<OrderDto>> GetOrdersByProjectAsync(int projectId);
    Task<IEnumerable<OrderDto>> GetOrdersByCustomerAsync(int customerId);
    Task<IEnumerable<OrderDto>> SearchOrdersAsync(OrderSearchDto searchDto);
    Task<OrderDto?> GetOrderByNumberAsync(string orderNumber);
    Task<bool> ExistsOrderByNumberAsync(string orderNumber);
    Task<bool> UpdateOrderStatusAsync(OrderStatusDto dto);
    Task<decimal> CalculateOrderTotalAsync(int orderId);
    Task<IEnumerable<OrderDto>> GetOrdersByDateRangeAsync(DateTime startDate, DateTime endDate);
}

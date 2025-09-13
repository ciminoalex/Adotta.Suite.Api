using ADOTTA.Backend.Core.Interfaces;
using ADOTTA.Backend.Core.Models;
using ADOTTA.Backend.Shared.DTOs.Common;
using ADOTTA.Backend.Shared.DTOs.Orders;
using ADOTTA.Backend.Shared.Exceptions;
using ADOTTA.Backend.Shared.Enums;
using AutoMapper;

namespace ADOTTA.Backend.Core.Services;

public class OrderService : IOrderService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public OrderService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<PagedResult<OrderDto>> GetOrdersAsync(PagedQuery query)
    {
        var orders = await _unitOfWork.Orders.GetAllAsync();
        
        // Apply search filter
        if (!string.IsNullOrEmpty(query.SearchTerm))
        {
            orders = orders.Where(o => 
                o.OrderNumber.Contains(query.SearchTerm, StringComparison.OrdinalIgnoreCase) ||
                (o.Notes != null && o.Notes.Contains(query.SearchTerm, StringComparison.OrdinalIgnoreCase)));
        }

        var totalCount = orders.Count();
        var pagedOrders = orders
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToList();

        var orderDtos = _mapper.Map<List<OrderDto>>(pagedOrders);
        return new PagedResult<OrderDto>(orderDtos, totalCount, query.PageNumber, query.PageSize);
    }

    public async Task<OrderDto?> GetOrderByIdAsync(int id)
    {
        var order = await _unitOfWork.Orders.GetByIdAsync(id);
        return order != null ? _mapper.Map<OrderDto>(order) : null;
    }

    public async Task<OrderDto> CreateOrderAsync(CreateOrderDto dto)
    {
        if (await ExistsOrderByNumberAsync(dto.OrderNumber))
        {
            throw new ConflictException($"Order with number '{dto.OrderNumber}' already exists");
        }

        var order = _mapper.Map<Order>(dto);
        order.CreatedAt = DateTime.UtcNow;
        order.Status = OrderStatus.Draft;

        var createdOrder = await _unitOfWork.Orders.AddAsync(order);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<OrderDto>(createdOrder);
    }

    public async Task<OrderDto> UpdateOrderAsync(UpdateOrderDto dto)
    {
        var order = await _unitOfWork.Orders.GetByIdAsync(dto.Id);
        if (order == null)
        {
            throw new NotFoundException("Order", dto.Id);
        }

        // Check order number uniqueness if number is being changed
        if (order.OrderNumber != dto.OrderNumber && await ExistsOrderByNumberAsync(dto.OrderNumber))
        {
            throw new ConflictException($"Order with number '{dto.OrderNumber}' already exists");
        }

        _mapper.Map(dto, order);
        await _unitOfWork.Orders.UpdateAsync(order);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<OrderDto>(order);
    }

    public async Task<bool> DeleteOrderAsync(int id)
    {
        var order = await _unitOfWork.Orders.GetByIdAsync(id);
        if (order == null)
        {
            return false;
        }

        await _unitOfWork.Orders.DeleteByIdAsync(id);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    public async Task<IEnumerable<OrderDto>> GetOrdersByStatusAsync(string status)
    {
        var orders = await _unitOfWork.Orders.GetAllAsync();
        var statusOrders = orders.Where(o => o.Status.ToString() == status);
        return _mapper.Map<IEnumerable<OrderDto>>(statusOrders);
    }

    public async Task<IEnumerable<OrderDto>> GetOrdersByProjectAsync(int projectId)
    {
        var orders = await _unitOfWork.Orders.GetAllAsync();
        var projectOrders = orders.Where(o => o.ProjectId == projectId);
        return _mapper.Map<IEnumerable<OrderDto>>(projectOrders);
    }

    public async Task<IEnumerable<OrderDto>> GetOrdersByCustomerAsync(int customerId)
    {
        var orders = await _unitOfWork.Orders.GetAllAsync();
        var customerOrders = orders.Where(o => o.CustomerId == customerId);
        return _mapper.Map<IEnumerable<OrderDto>>(customerOrders);
    }

    public async Task<IEnumerable<OrderDto>> SearchOrdersAsync(OrderSearchDto searchDto)
    {
        var orders = await _unitOfWork.Orders.GetAllAsync();
        
        if (!string.IsNullOrEmpty(searchDto.SearchTerm))
        {
            orders = orders.Where(o => 
                o.OrderNumber.Contains(searchDto.SearchTerm, StringComparison.OrdinalIgnoreCase) ||
                (o.Notes != null && o.Notes.Contains(searchDto.SearchTerm, StringComparison.OrdinalIgnoreCase)));
        }

        if (!string.IsNullOrEmpty(searchDto.Status))
        {
            if (Enum.TryParse<OrderStatus>(searchDto.Status, out var status))
            {
                orders = orders.Where(o => o.Status == status);
            }
        }

        if (searchDto.ProjectId.HasValue)
        {
            orders = orders.Where(o => o.ProjectId == searchDto.ProjectId.Value);
        }

        if (searchDto.CustomerId.HasValue)
        {
            orders = orders.Where(o => o.CustomerId == searchDto.CustomerId.Value);
        }

        if (searchDto.StartDate.HasValue)
        {
            orders = orders.Where(o => o.OrderDate >= searchDto.StartDate.Value);
        }

        if (searchDto.EndDate.HasValue)
        {
            orders = orders.Where(o => o.OrderDate <= searchDto.EndDate.Value);
        }

        return _mapper.Map<IEnumerable<OrderDto>>(orders);
    }

    public async Task<OrderDto?> GetOrderByNumberAsync(string orderNumber)
    {
        var orders = await _unitOfWork.Orders.GetAllAsync();
        var order = orders.FirstOrDefault(o => o.OrderNumber == orderNumber);
        return order != null ? _mapper.Map<OrderDto>(order) : null;
    }

    public async Task<bool> UpdateOrderStatusAsync(OrderStatusDto dto)
    {
        var order = await _unitOfWork.Orders.GetByIdAsync(dto.Id);
        if (order == null)
        {
            return false;
        }

        if (Enum.TryParse<OrderStatus>(dto.Status, out var status))
        {
            order.Status = status;
        }
        await _unitOfWork.Orders.UpdateAsync(order);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    public async Task<decimal> CalculateOrderTotalAsync(int id)
    {
        var order = await _unitOfWork.Orders.GetByIdAsync(id);
        if (order == null)
        {
            throw new NotFoundException("Order", id);
        }

        var orderItems = await _unitOfWork.OrderItems.GetAllAsync();
        var items = orderItems.Where(oi => oi.OrderId == id);
        
        return items.Sum(oi => oi.Quantity * oi.UnitPrice);
    }

    public async Task<IEnumerable<OrderDto>> GetOrdersByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        var orders = await _unitOfWork.Orders.GetAllAsync();
        var dateRangeOrders = orders.Where(o => o.OrderDate >= startDate && o.OrderDate <= endDate);
        return _mapper.Map<IEnumerable<OrderDto>>(dateRangeOrders);
    }

    public async Task<bool> ExistsOrderByNumberAsync(string orderNumber)
    {
        var orders = await _unitOfWork.Orders.GetAllAsync();
        return orders.Any(o => o.OrderNumber == orderNumber);
    }
}
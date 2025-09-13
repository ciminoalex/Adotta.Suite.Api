using ADOTTA.Backend.Core.Interfaces;
using ADOTTA.Backend.Core.Models;
using ADOTTA.Backend.Infrastructure.Data;
using ADOTTA.Backend.Shared.Enums;
using Microsoft.EntityFrameworkCore;

namespace ADOTTA.Backend.Infrastructure.Repositories;

public class OrderRepository : Repository<Order>, IOrderRepository
{
    public OrderRepository(ADOTTADbContext context) : base(context)
    {
    }

    public async Task<Order?> GetByOrderNumberAsync(string orderNumber)
    {
        return await _context.Orders
            .FirstOrDefaultAsync(o => o.OrderNumber == orderNumber);
    }

    public async Task<IEnumerable<Order>> GetByStatusAsync(OrderStatus status)
    {
        return await _context.Orders
            .Where(o => o.Status == status)
            .ToListAsync();
    }

    public async Task<IEnumerable<Order>> GetByProjectAsync(int projectId)
    {
        return await _context.Orders
            .Where(o => o.ProjectId == projectId)
            .ToListAsync();
    }

    public async Task<IEnumerable<Order>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        return await _context.Orders
            .Where(o => o.OrderDate >= startDate && o.OrderDate <= endDate)
            .ToListAsync();
    }

    public async Task<decimal> GetTotalValueAsync(DateTime? startDate = null, DateTime? endDate = null)
    {
        var query = _context.Orders.AsQueryable();
        
        if (startDate.HasValue)
            query = query.Where(o => o.OrderDate >= startDate.Value);
        
        if (endDate.HasValue)
            query = query.Where(o => o.OrderDate <= endDate.Value);

        return await query.SumAsync(o => o.TotalAmount);
    }

    public async Task<IEnumerable<Order>> SearchAsync(string searchTerm)
    {
        return await _context.Orders
            .Where(o => o.OrderNumber.Contains(searchTerm) || 
                       o.CustomerName.Contains(searchTerm) || 
                       o.ProjectName.Contains(searchTerm))
            .ToListAsync();
    }
}

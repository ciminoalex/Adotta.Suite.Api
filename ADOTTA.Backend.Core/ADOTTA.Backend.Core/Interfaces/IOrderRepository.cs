using ADOTTA.Backend.Core.Models;
using ADOTTA.Backend.Shared.Enums;

namespace ADOTTA.Backend.Core.Interfaces;

public interface IOrderRepository : IRepository<Order>
{
    Task<Order?> GetByOrderNumberAsync(string orderNumber);
    Task<IEnumerable<Order>> GetByStatusAsync(OrderStatus status);
    Task<IEnumerable<Order>> GetByProjectAsync(int projectId);
    Task<IEnumerable<Order>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);
    Task<decimal> GetTotalValueAsync(DateTime? startDate = null, DateTime? endDate = null);
    Task<IEnumerable<Order>> SearchAsync(string searchTerm);
}

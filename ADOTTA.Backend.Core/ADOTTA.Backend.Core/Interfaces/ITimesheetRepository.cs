using ADOTTA.Backend.Core.Models;

namespace ADOTTA.Backend.Core.Interfaces;

public interface ITimesheetRepository : IRepository<TimesheetEntry>
{
    Task<IEnumerable<TimesheetEntry>> GetByUserAsync(int userId);
    Task<IEnumerable<TimesheetEntry>> GetByProjectAsync(int projectId);
    Task<IEnumerable<TimesheetEntry>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);
    Task<decimal> GetTotalHoursByUserAsync(int userId, DateTime? startDate = null, DateTime? endDate = null);
    Task<decimal> GetTotalHoursByProjectAsync(int projectId, DateTime? startDate = null, DateTime? endDate = null);
}

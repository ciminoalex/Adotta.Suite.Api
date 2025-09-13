using ADOTTA.Backend.Core.Interfaces;
using ADOTTA.Backend.Core.Models;
using ADOTTA.Backend.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ADOTTA.Backend.Infrastructure.Repositories;

public class TimesheetRepository : Repository<TimesheetEntry>, ITimesheetRepository
{
    public TimesheetRepository(ADOTTADbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<TimesheetEntry>> GetByUserAsync(int userId)
    {
        return await _context.TimesheetEntries
            .Where(t => t.UserId == userId)
            .ToListAsync();
    }

    public async Task<IEnumerable<TimesheetEntry>> GetByProjectAsync(int projectId)
    {
        return await _context.TimesheetEntries
            .Where(t => t.ProjectId == projectId)
            .ToListAsync();
    }

    public async Task<IEnumerable<TimesheetEntry>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        return await _context.TimesheetEntries
            .Where(t => t.Date >= startDate && t.Date <= endDate)
            .ToListAsync();
    }

    public async Task<decimal> GetTotalHoursByUserAsync(int userId, DateTime? startDate = null, DateTime? endDate = null)
    {
        var query = _context.TimesheetEntries.Where(t => t.UserId == userId);
        
        if (startDate.HasValue)
            query = query.Where(t => t.Date >= startDate.Value);
        
        if (endDate.HasValue)
            query = query.Where(t => t.Date <= endDate.Value);

        return await query.SumAsync(t => t.Hours);
    }

    public async Task<decimal> GetTotalHoursByProjectAsync(int projectId, DateTime? startDate = null, DateTime? endDate = null)
    {
        var query = _context.TimesheetEntries.Where(t => t.ProjectId == projectId);
        
        if (startDate.HasValue)
            query = query.Where(t => t.Date >= startDate.Value);
        
        if (endDate.HasValue)
            query = query.Where(t => t.Date <= endDate.Value);

        return await query.SumAsync(t => t.Hours);
    }
}

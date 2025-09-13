using ADOTTA.Backend.Shared.DTOs.Common;
using ADOTTA.Backend.Shared.DTOs.Timesheets;

namespace ADOTTA.Backend.Core.Interfaces;

public interface ITimesheetService
{
    Task<PagedResult<TimesheetDto>> GetTimesheetsAsync(PagedQuery query);
    Task<TimesheetDto?> GetTimesheetByIdAsync(int id);
    Task<TimesheetDto> CreateTimesheetAsync(CreateTimesheetDto dto);
    Task<TimesheetDto> UpdateTimesheetAsync(UpdateTimesheetDto dto);
    Task<bool> DeleteTimesheetAsync(int id);
    Task<IEnumerable<TimesheetDto>> GetTimesheetsByUserAsync(int userId);
    Task<IEnumerable<TimesheetDto>> GetTimesheetsByProjectAsync(int projectId);
    Task<IEnumerable<TimesheetDto>> GetTimesheetsByDateRangeAsync(DateTime startDate, DateTime endDate);
    Task<IEnumerable<TimesheetDto>> GetTimesheetsByWeekAsync(int year, int week);
    Task<IEnumerable<TimesheetDto>> GetTimesheetsByMonthAsync(int year, int month);
    Task<IEnumerable<TimesheetSummaryDto>> GetTimesheetSummaryAsync(int userId, DateTime startDate, DateTime endDate);
    Task<bool> ApproveTimesheetAsync(int id, ApproveTimesheetDto dto);
    Task<bool> RejectTimesheetAsync(int id, string reason);
    Task<IEnumerable<TimesheetDto>> GetPendingApprovalsAsync(int approverId);
    Task<decimal> GetTotalHoursByUserAsync(int userId, DateTime startDate, DateTime endDate);
    Task<decimal> GetTotalHoursByProjectAsync(int projectId, DateTime startDate, DateTime endDate);
}

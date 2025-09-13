using ADOTTA.Backend.Core.Interfaces;
using ADOTTA.Backend.Core.Models;
using ADOTTA.Backend.Shared.DTOs.Common;
using ADOTTA.Backend.Shared.DTOs.Timesheets;
using ADOTTA.Backend.Shared.Exceptions;
using AutoMapper;

namespace ADOTTA.Backend.Core.Services;

public class TimesheetService : ITimesheetService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public TimesheetService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<PagedResult<TimesheetDto>> GetTimesheetsAsync(PagedQuery query)
    {
        var timesheets = await _unitOfWork.TimesheetEntries.GetAllAsync();
        
        // Apply search filter
        if (!string.IsNullOrEmpty(query.SearchTerm))
        {
            timesheets = timesheets.Where(t => 
                t.Description.Contains(query.SearchTerm, StringComparison.OrdinalIgnoreCase));
        }

        var totalCount = timesheets.Count();
        var pagedTimesheets = timesheets
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToList();

        var timesheetDtos = _mapper.Map<List<TimesheetDto>>(pagedTimesheets);
        return new PagedResult<TimesheetDto>(timesheetDtos, totalCount, query.PageNumber, query.PageSize);
    }

    public async Task<TimesheetDto?> GetTimesheetByIdAsync(int id)
    {
        var timesheet = await _unitOfWork.TimesheetEntries.GetByIdAsync(id);
        return timesheet != null ? _mapper.Map<TimesheetDto>(timesheet) : null;
    }

    public async Task<TimesheetDto> CreateTimesheetAsync(CreateTimesheetDto dto)
    {
        var timesheet = _mapper.Map<TimesheetEntry>(dto);
        timesheet.CreatedAt = DateTime.UtcNow;
        timesheet.IsApproved = false;

        var createdTimesheet = await _unitOfWork.TimesheetEntries.AddAsync(timesheet);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<TimesheetDto>(createdTimesheet);
    }

    public async Task<TimesheetDto> UpdateTimesheetAsync(UpdateTimesheetDto dto)
    {
        var timesheet = await _unitOfWork.TimesheetEntries.GetByIdAsync(dto.Id);
        if (timesheet == null)
        {
            throw new NotFoundException("Timesheet", dto.Id);
        }

        _mapper.Map(dto, timesheet);
        await _unitOfWork.TimesheetEntries.UpdateAsync(timesheet);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<TimesheetDto>(timesheet);
    }

    public async Task<bool> DeleteTimesheetAsync(int id)
    {
        var timesheet = await _unitOfWork.TimesheetEntries.GetByIdAsync(id);
        if (timesheet == null)
        {
            return false;
        }

        await _unitOfWork.TimesheetEntries.DeleteByIdAsync(id);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    public async Task<IEnumerable<TimesheetDto>> GetTimesheetsByUserAsync(int userId)
    {
        var timesheets = await _unitOfWork.TimesheetEntries.GetByUserAsync(userId);
        return _mapper.Map<IEnumerable<TimesheetDto>>(timesheets);
    }

    public async Task<IEnumerable<TimesheetDto>> GetTimesheetsByProjectAsync(int projectId)
    {
        var timesheets = await _unitOfWork.TimesheetEntries.GetByProjectAsync(projectId);
        return _mapper.Map<IEnumerable<TimesheetDto>>(timesheets);
    }

    public async Task<IEnumerable<TimesheetDto>> GetTimesheetsByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        var timesheets = await _unitOfWork.TimesheetEntries.GetByDateRangeAsync(startDate, endDate);
        return _mapper.Map<IEnumerable<TimesheetDto>>(timesheets);
    }

    public async Task<IEnumerable<TimesheetDto>> GetTimesheetsByWeekAsync(int year, int week)
    {
        var startDate = GetFirstDayOfWeek(year, week);
        var endDate = startDate.AddDays(6);
        
        var timesheets = await _unitOfWork.TimesheetEntries.GetByDateRangeAsync(startDate, endDate);
        return _mapper.Map<IEnumerable<TimesheetDto>>(timesheets);
    }

    public async Task<IEnumerable<TimesheetDto>> GetTimesheetsByMonthAsync(int year, int month)
    {
        var startDate = new DateTime(year, month, 1);
        var endDate = startDate.AddMonths(1).AddDays(-1);
        
        var timesheets = await _unitOfWork.TimesheetEntries.GetByDateRangeAsync(startDate, endDate);
        return _mapper.Map<IEnumerable<TimesheetDto>>(timesheets);
    }

    public async Task<IEnumerable<TimesheetSummaryDto>> GetTimesheetSummaryAsync(int userId, DateTime startDate, DateTime endDate)
    {
        var timesheets = await _unitOfWork.TimesheetEntries.GetByDateRangeAsync(startDate, endDate);
        var userTimesheets = timesheets.Where(t => t.UserId == userId);

        var summary = userTimesheets
            .GroupBy(t => t.Date.Date)
            .Select(g => new TimesheetSummaryDto
            {
                Date = g.Key,
                TotalHours = g.Sum(t => t.Hours),
                // ProjectCount and CategoryCount would need to be added to TimesheetSummaryDto
            })
            .OrderBy(s => s.Date);

        return summary;
    }

    public async Task<bool> ApproveTimesheetAsync(int id, ApproveTimesheetDto dto)
    {
        var timesheet = await _unitOfWork.TimesheetEntries.GetByIdAsync(id);
        if (timesheet == null)
        {
            return false;
        }

        timesheet.IsApproved = true;
        // timesheet.ApprovedBy = dto.ApprovedBy; // Property doesn't exist in model
        timesheet.ApprovedAt = DateTime.UtcNow;
        // timesheet.ApprovalNotes = dto.Notes; // Property doesn't exist in model

        await _unitOfWork.TimesheetEntries.UpdateAsync(timesheet);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    public async Task<bool> RejectTimesheetAsync(int id, string reason)
    {
        var timesheet = await _unitOfWork.TimesheetEntries.GetByIdAsync(id);
        if (timesheet == null)
        {
            return false;
        }

        timesheet.IsApproved = false;
        // timesheet.ApprovalNotes = reason; // Property doesn't exist in model

        await _unitOfWork.TimesheetEntries.UpdateAsync(timesheet);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    public async Task<IEnumerable<TimesheetDto>> GetPendingApprovalsAsync(int approverId)
    {
        var timesheets = await _unitOfWork.TimesheetEntries.GetAllAsync();
        var pendingTimesheets = timesheets.Where(t => !t.IsApproved);
        return _mapper.Map<IEnumerable<TimesheetDto>>(pendingTimesheets);
    }

    public async Task<decimal> GetTotalHoursByUserAsync(int userId, DateTime startDate, DateTime endDate)
    {
        return await _unitOfWork.TimesheetEntries.GetTotalHoursByUserAsync(userId, startDate, endDate);
    }

    public async Task<decimal> GetTotalHoursByProjectAsync(int projectId, DateTime startDate, DateTime endDate)
    {
        return await _unitOfWork.TimesheetEntries.GetTotalHoursByProjectAsync(projectId, startDate, endDate);
    }

    private static DateTime GetFirstDayOfWeek(int year, int week)
    {
        var jan1 = new DateTime(year, 1, 1);
        var daysOffset = DayOfWeek.Monday - jan1.DayOfWeek;
        var firstMonday = jan1.AddDays(daysOffset);
        var firstWeek = firstMonday.AddDays((week - 1) * 7);
        return firstWeek;
    }
}
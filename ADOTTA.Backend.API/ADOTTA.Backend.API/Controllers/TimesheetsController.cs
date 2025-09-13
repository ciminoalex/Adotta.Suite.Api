using ADOTTA.Backend.Core.Interfaces;
using ADOTTA.Backend.Shared.DTOs.Common;
using ADOTTA.Backend.Shared.DTOs.Timesheets;
using ADOTTA.Backend.Shared.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ADOTTA.Backend.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TimesheetsController : ControllerBase
{
    private readonly ITimesheetService _timesheetService;
    private readonly ILogger<TimesheetsController> _logger;

    public TimesheetsController(ITimesheetService timesheetService, ILogger<TimesheetsController> logger)
    {
        _timesheetService = timesheetService;
        _logger = logger;
    }

    /// <summary>
    /// Get all timesheets with pagination and filtering
    /// </summary>
    /// <param name="query">Pagination and search parameters</param>
    /// <returns>Paginated list of timesheets</returns>
    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<TimesheetDto>>>> GetTimesheets([FromQuery] PagedQuery query)
    {
        try
        {
            var result = await _timesheetService.GetTimesheetsAsync(query);
            return Ok(ApiResponse<PagedResult<TimesheetDto>>.SuccessResult(result, "Timesheets retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving timesheets");
            return StatusCode(500, ApiResponse<PagedResult<TimesheetDto>>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Get timesheet by ID
    /// </summary>
    /// <param name="id">Timesheet ID</param>
    /// <returns>Timesheet details</returns>
    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<TimesheetDto>>> GetTimesheet(int id)
    {
        try
        {
            var timesheet = await _timesheetService.GetTimesheetByIdAsync(id);
            if (timesheet == null)
            {
                return NotFound(ApiResponse<TimesheetDto>.ErrorResult("Timesheet not found"));
            }

            return Ok(ApiResponse<TimesheetDto>.SuccessResult(timesheet, "Timesheet retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving timesheet with ID: {TimesheetId}", id);
            return StatusCode(500, ApiResponse<TimesheetDto>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Create a new timesheet entry
    /// </summary>
    /// <param name="dto">Timesheet creation data</param>
    /// <returns>Created timesheet</returns>
    [HttpPost]
    public async Task<ActionResult<ApiResponse<TimesheetDto>>> CreateTimesheet([FromBody] CreateTimesheetDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<TimesheetDto>.ErrorResult("Invalid request data",
                    ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
            }

            var timesheet = await _timesheetService.CreateTimesheetAsync(dto);
            return CreatedAtAction(nameof(GetTimesheet), new { id = timesheet.Id },
                ApiResponse<TimesheetDto>.SuccessResult(timesheet, "Timesheet created successfully"));
        }
        catch (ConflictException ex)
        {
            _logger.LogWarning("Timesheet creation failed: {Reason}", ex.Message);
            return Conflict(ApiResponse<TimesheetDto>.ErrorResult(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating timesheet");
            return StatusCode(500, ApiResponse<TimesheetDto>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Update an existing timesheet
    /// </summary>
    /// <param name="id">Timesheet ID</param>
    /// <param name="dto">Timesheet update data</param>
    /// <returns>Updated timesheet</returns>
    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<TimesheetDto>>> UpdateTimesheet(int id, [FromBody] UpdateTimesheetDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<TimesheetDto>.ErrorResult("Invalid request data",
                    ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
            }

            if (id != dto.Id)
            {
                return BadRequest(ApiResponse<TimesheetDto>.ErrorResult("ID mismatch"));
            }

            var timesheet = await _timesheetService.UpdateTimesheetAsync(dto);
            return Ok(ApiResponse<TimesheetDto>.SuccessResult(timesheet, "Timesheet updated successfully"));
        }
        catch (NotFoundException ex)
        {
            _logger.LogWarning("Timesheet update failed: {Reason}", ex.Message);
            return NotFound(ApiResponse<TimesheetDto>.ErrorResult(ex.Message));
        }
        catch (ConflictException ex)
        {
            _logger.LogWarning("Timesheet update failed: {Reason}", ex.Message);
            return Conflict(ApiResponse<TimesheetDto>.ErrorResult(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating timesheet with ID: {TimesheetId}", id);
            return StatusCode(500, ApiResponse<TimesheetDto>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Delete a timesheet
    /// </summary>
    /// <param name="id">Timesheet ID</param>
    /// <returns>Success status</returns>
    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse>> DeleteTimesheet(int id)
    {
        try
        {
            var success = await _timesheetService.DeleteTimesheetAsync(id);
            if (success)
            {
                return Ok(ApiResponse.SuccessResult("Timesheet deleted successfully"));
            }
            else
            {
                return NotFound(ApiResponse.ErrorResult("Timesheet not found"));
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting timesheet with ID: {TimesheetId}", id);
            return StatusCode(500, ApiResponse.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Get timesheets by user
    /// </summary>
    /// <param name="userId">User ID</param>
    /// <returns>List of timesheets for the user</returns>
    [HttpGet("by-user/{userId}")]
    public async Task<ActionResult<ApiResponse<IEnumerable<TimesheetDto>>>> GetTimesheetsByUser(int userId)
    {
        try
        {
            var timesheets = await _timesheetService.GetTimesheetsByUserAsync(userId);
            return Ok(ApiResponse<IEnumerable<TimesheetDto>>.SuccessResult(timesheets, "Timesheets retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving timesheets for user ID: {UserId}", userId);
            return StatusCode(500, ApiResponse<IEnumerable<TimesheetDto>>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Get timesheets by project
    /// </summary>
    /// <param name="projectId">Project ID</param>
    /// <returns>List of timesheets for the project</returns>
    [HttpGet("by-project/{projectId}")]
    public async Task<ActionResult<ApiResponse<IEnumerable<TimesheetDto>>>> GetTimesheetsByProject(int projectId)
    {
        try
        {
            var timesheets = await _timesheetService.GetTimesheetsByProjectAsync(projectId);
            return Ok(ApiResponse<IEnumerable<TimesheetDto>>.SuccessResult(timesheets, "Timesheets retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving timesheets for project ID: {ProjectId}", projectId);
            return StatusCode(500, ApiResponse<IEnumerable<TimesheetDto>>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Get timesheets by date range
    /// </summary>
    /// <param name="startDate">Start date</param>
    /// <param name="endDate">End date</param>
    /// <returns>List of timesheets in the date range</returns>
    [HttpGet("by-date-range")]
    public async Task<ActionResult<ApiResponse<IEnumerable<TimesheetDto>>>> GetTimesheetsByDateRange(
        [FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
    {
        try
        {
            var timesheets = await _timesheetService.GetTimesheetsByDateRangeAsync(startDate, endDate);
            return Ok(ApiResponse<IEnumerable<TimesheetDto>>.SuccessResult(timesheets, "Timesheets retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving timesheets for date range: {StartDate} - {EndDate}", startDate, endDate);
            return StatusCode(500, ApiResponse<IEnumerable<TimesheetDto>>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Get timesheets by week
    /// </summary>
    /// <param name="year">Year</param>
    /// <param name="week">Week number</param>
    /// <returns>List of timesheets for the week</returns>
    [HttpGet("by-week/{year}/{week}")]
    public async Task<ActionResult<ApiResponse<IEnumerable<TimesheetDto>>>> GetTimesheetsByWeek(int year, int week)
    {
        try
        {
            var timesheets = await _timesheetService.GetTimesheetsByWeekAsync(year, week);
            return Ok(ApiResponse<IEnumerable<TimesheetDto>>.SuccessResult(timesheets, "Timesheets retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving timesheets for week {Week} of year {Year}", week, year);
            return StatusCode(500, ApiResponse<IEnumerable<TimesheetDto>>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Get timesheets by month
    /// </summary>
    /// <param name="year">Year</param>
    /// <param name="month">Month</param>
    /// <returns>List of timesheets for the month</returns>
    [HttpGet("by-month/{year}/{month}")]
    public async Task<ActionResult<ApiResponse<IEnumerable<TimesheetDto>>>> GetTimesheetsByMonth(int year, int month)
    {
        try
        {
            var timesheets = await _timesheetService.GetTimesheetsByMonthAsync(year, month);
            return Ok(ApiResponse<IEnumerable<TimesheetDto>>.SuccessResult(timesheets, "Timesheets retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving timesheets for month {Month} of year {Year}", month, year);
            return StatusCode(500, ApiResponse<IEnumerable<TimesheetDto>>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Get timesheet summary for user
    /// </summary>
    /// <param name="userId">User ID</param>
    /// <param name="startDate">Start date</param>
    /// <param name="endDate">End date</param>
    /// <returns>Timesheet summary</returns>
    [HttpGet("summary/{userId}")]
    public async Task<ActionResult<ApiResponse<IEnumerable<TimesheetSummaryDto>>>> GetTimesheetSummary(
        int userId, [FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
    {
        try
        {
            var summary = await _timesheetService.GetTimesheetSummaryAsync(userId, startDate, endDate);
            return Ok(ApiResponse<IEnumerable<TimesheetSummaryDto>>.SuccessResult(summary, "Timesheet summary retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving timesheet summary for user ID: {UserId}", userId);
            return StatusCode(500, ApiResponse<IEnumerable<TimesheetSummaryDto>>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Approve timesheet
    /// </summary>
    /// <param name="id">Timesheet ID</param>
    /// <param name="dto">Approval data</param>
    /// <returns>Success status</returns>
    [HttpPut("{id}/approve")]
    public async Task<ActionResult<ApiResponse>> ApproveTimesheet(int id, [FromBody] ApproveTimesheetDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse.ErrorResult("Invalid request data",
                    ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
            }

            var success = await _timesheetService.ApproveTimesheetAsync(id, dto);
            if (success)
            {
                return Ok(ApiResponse.SuccessResult("Timesheet approved successfully"));
            }
            else
            {
                return NotFound(ApiResponse.ErrorResult("Timesheet not found"));
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error approving timesheet with ID: {TimesheetId}", id);
            return StatusCode(500, ApiResponse.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Reject timesheet
    /// </summary>
    /// <param name="id">Timesheet ID</param>
    /// <param name="reason">Rejection reason</param>
    /// <returns>Success status</returns>
    [HttpPut("{id}/reject")]
    public async Task<ActionResult<ApiResponse>> RejectTimesheet(int id, [FromBody] string reason)
    {
        try
        {
            var success = await _timesheetService.RejectTimesheetAsync(id, reason);
            if (success)
            {
                return Ok(ApiResponse.SuccessResult("Timesheet rejected successfully"));
            }
            else
            {
                return NotFound(ApiResponse.ErrorResult("Timesheet not found"));
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error rejecting timesheet with ID: {TimesheetId}", id);
            return StatusCode(500, ApiResponse.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Get pending approvals for approver
    /// </summary>
    /// <param name="approverId">Approver ID</param>
    /// <returns>List of pending timesheets</returns>
    [HttpGet("pending-approvals/{approverId}")]
    public async Task<ActionResult<ApiResponse<IEnumerable<TimesheetDto>>>> GetPendingApprovals(int approverId)
    {
        try
        {
            var timesheets = await _timesheetService.GetPendingApprovalsAsync(approverId);
            return Ok(ApiResponse<IEnumerable<TimesheetDto>>.SuccessResult(timesheets, "Pending approvals retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving pending approvals for approver ID: {ApproverId}", approverId);
            return StatusCode(500, ApiResponse<IEnumerable<TimesheetDto>>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Get total hours by user
    /// </summary>
    /// <param name="userId">User ID</param>
    /// <param name="startDate">Start date</param>
    /// <param name="endDate">End date</param>
    /// <returns>Total hours</returns>
    [HttpGet("total-hours/user/{userId}")]
    public async Task<ActionResult<ApiResponse<decimal>>> GetTotalHoursByUser(int userId, [FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
    {
        try
        {
            var totalHours = await _timesheetService.GetTotalHoursByUserAsync(userId, startDate, endDate);
            return Ok(ApiResponse<decimal>.SuccessResult(totalHours, "Total hours retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving total hours for user ID: {UserId}", userId);
            return StatusCode(500, ApiResponse<decimal>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Get total hours by project
    /// </summary>
    /// <param name="projectId">Project ID</param>
    /// <param name="startDate">Start date</param>
    /// <param name="endDate">End date</param>
    /// <returns>Total hours</returns>
    [HttpGet("total-hours/project/{projectId}")]
    public async Task<ActionResult<ApiResponse<decimal>>> GetTotalHoursByProject(int projectId, [FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
    {
        try
        {
            var totalHours = await _timesheetService.GetTotalHoursByProjectAsync(projectId, startDate, endDate);
            return Ok(ApiResponse<decimal>.SuccessResult(totalHours, "Total hours retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving total hours for project ID: {ProjectId}", projectId);
            return StatusCode(500, ApiResponse<decimal>.ErrorResult("An unexpected error occurred"));
        }
    }
}

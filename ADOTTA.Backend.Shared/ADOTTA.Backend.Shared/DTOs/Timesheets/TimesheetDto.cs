using System.ComponentModel.DataAnnotations;

namespace ADOTTA.Backend.Shared.DTOs.Timesheets;

public class TimesheetDto
{
    public int Id { get; set; }
    
    public int UserId { get; set; }
    public string? UserName { get; set; }
    
    public int? ProjectId { get; set; }
    public string? ProjectName { get; set; }
    
    [Required]
    public DateTime Date { get; set; }
    
    public string? StartTime { get; set; }
    
    public string? EndTime { get; set; }
    
    public string? Activity { get; set; }
    
    public string? Description { get; set; }
    
    [Required]
    [Range(0, 24)]
    public decimal Hours { get; set; }
    
    public string Category { get; set; } = string.Empty;
    
    public string? Location { get; set; }
    
    public bool IsApproved { get; set; }
    
    public int? ApprovedBy { get; set; }
    public string? ApprovedByName { get; set; }
    
    public DateTime? ApprovedAt { get; set; }
    
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class CreateTimesheetDto
{
    [Required]
    public int UserId { get; set; }
    
    public int? ProjectId { get; set; }
    
    [Required]
    public DateTime Date { get; set; }
    
    public string? StartTime { get; set; }
    
    public string? EndTime { get; set; }
    
    public string? Activity { get; set; }
    
    public string? Description { get; set; }
    
    [Required]
    [Range(0, 24)]
    public decimal Hours { get; set; }
    
    [Required]
    public string Category { get; set; } = string.Empty;
    
    public string? Location { get; set; }
}

public class UpdateTimesheetDto : CreateTimesheetDto
{
    public int Id { get; set; }
}

public class ApproveTimesheetDto
{
    [Required]
    public int Id { get; set; }
    
    public string? Notes { get; set; }
}

public class TimesheetSearchDto
{
    public int? UserId { get; set; }
    public int? ProjectId { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? Category { get; set; }
    public bool? IsApproved { get; set; }
    public int? ApprovedBy { get; set; }
}

public class TimesheetSummaryDto
{
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public decimal TotalHours { get; set; }
    public int EntryCount { get; set; }
    public List<TimesheetDto> Entries { get; set; } = new();
}

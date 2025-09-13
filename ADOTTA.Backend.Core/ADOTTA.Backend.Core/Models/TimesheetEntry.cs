using ADOTTA.Backend.Shared.Enums;

namespace ADOTTA.Backend.Core.Models;

public class TimesheetEntry
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public int? ProjectId { get; set; }
    public Project? Project { get; set; }
    public string? ProjectName { get; set; }
    public DateTime Date { get; set; }
    public string? StartTime { get; set; }
    public string? EndTime { get; set; }
    public string? Activity { get; set; }
    public string? Description { get; set; }
    public decimal Hours { get; set; }
    public TimesheetCategory Category { get; set; }
    public string? Location { get; set; }
    public bool IsApproved { get; set; }
    public int? ApprovedBy { get; set; }
    public User? ApprovedByUser { get; set; }
    public DateTime? ApprovedAt { get; set; }
    
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

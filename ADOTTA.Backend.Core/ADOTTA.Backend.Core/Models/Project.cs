using ADOTTA.Backend.Shared.Enums;

namespace ADOTTA.Backend.Core.Models;

public class Project
{
    public int Id { get; set; }
    public string CommessaNumber { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Code { get; set; }
    
    // Relazioni con tabelle collegate
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;
    public int StateId { get; set; }
    public ProjectState State { get; set; } = null!;
    public int CityId { get; set; }
    public ProjectCity City { get; set; } = null!;
    public int TechnicalTeamId { get; set; }
    public TechnicalTeam TechnicalTeam { get; set; } = null!;
    public int AplTeamId { get; set; }
    public AplTeam AplTeam { get; set; } = null!;
    public int? SalesId { get; set; }
    public Sales? Sales { get; set; }
    public int? ProjectManagerId { get; set; }
    public ProjectManager? ProjectManager { get; set; }
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public int InstallationTeamId { get; set; }
    public InstallationTeam InstallationTeam { get; set; } = null!;
    
    // Campi data/numerici
    public DateTime InstallationStartDate { get; set; }
    public DateTime InstallationEndDate { get; set; }
    public decimal LinearFootQuantity { get; set; }
    public decimal SquareMetersQuantity { get; set; }
    public int ProgressPercentage { get; set; }
    
    // Campi legacy per compatibilità
    public string? LocationCity { get; set; }
    public string? LocationCountry { get; set; }
    public string? GlobalStatus { get; set; }
    public int? CountdownWeeks { get; set; }
    public string? Description { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public decimal? Budget { get; set; }
    public decimal? ActualCost { get; set; }
    public int? Progress { get; set; }
    public string? ProjectManagerName { get; set; }
    public int? TeamId { get; set; }
    public string? Notes { get; set; }
    
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    
    // Navigation properties
    public ICollection<ProjectComponent> Components { get; set; } = new List<ProjectComponent>();
    public ICollection<ProjectTask> Tasks { get; set; } = new List<ProjectTask>();
    public ICollection<Milestone> Milestones { get; set; } = new List<Milestone>();
    public ICollection<ProjectDocument> Documents { get; set; } = new List<ProjectDocument>();
    public ICollection<TimesheetEntry> TimesheetEntries { get; set; } = new List<TimesheetEntry>();
    public ICollection<Order> Orders { get; set; } = new List<Order>();
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    public ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
}

public class ProjectComponent
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public Project Project { get; set; } = null!;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Type { get; set; }
    public decimal Quantity { get; set; }
    public string? Unit { get; set; }
    public decimal? UnitPrice { get; set; }
    public decimal? TotalPrice { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class ProjectTask
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public Project Project { get; set; } = null!;
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public TaskStatus Status { get; set; }
    public TaskPriority Priority { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime? CompletedDate { get; set; }
    public int? AssignedToUserId { get; set; }
    public User? AssignedToUser { get; set; }
    public int? ParentTaskId { get; set; }
    public ProjectTask? ParentTask { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    
    public ICollection<ProjectTask> Subtasks { get; set; } = new List<ProjectTask>();
}

public class Milestone
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public Project Project { get; set; } = null!;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime TargetDate { get; set; }
    public DateTime? CompletedDate { get; set; }
    public MilestoneStatus Status { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class ProjectDocument
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public Project Project { get; set; } = null!;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public DocumentType Type { get; set; }
    public int UploadedByUserId { get; set; }
    public User UploadedByUser { get; set; } = null!;
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public enum TaskStatus
{
    NotStarted,
    InProgress,
    Completed,
    OnHold,
    Cancelled
}

public enum TaskPriority
{
    Low,
    Medium,
    High,
    Critical
}

public enum MilestoneStatus
{
    NotStarted,
    InProgress,
    Completed,
    Overdue,
    Cancelled
}

public enum DocumentType
{
    Contract,
    Specification,
    Drawing,
    Photo,
    Report,
    Other
}

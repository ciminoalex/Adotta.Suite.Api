namespace ADOTTA.Backend.Shared.Enums;

public enum UserRole
{
    Admin,
    PM,        // Project Manager
    Timesheet
}

public enum TimesheetCategory
{
    Development,
    Testing,
    Meeting,
    Documentation,
    Support,
    Training,
    Other
}

public enum MaterialCategory
{
    Panels,
    Frames,
    Hardware,
    Glass,
    Accessories,
    Tools,
    Other
}

public enum OrderStatus
{
    Draft,
    Confirmed,
    InProduction,
    ReadyForDelivery,
    Delivered,
    Cancelled
}

public enum AuditAction
{
    Create,
    Update,
    Delete
}

public enum TeamRole
{
    Leader,
    Member,
    Viewer
}

public enum ProjectStatus
{
    Todo,
    Ongoing,
    Done,
    NotRequired,
    Hold,
    Critical
}

public enum TeamType
{
    Technical,
    Sales,
    Installation,
    ProjectManagement,
    General
}

using ADOTTA.Backend.Core.Models;

namespace ADOTTA.Backend.Core.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IRepository<Project> Projects { get; }
    ICustomerRepository Customers { get; }
    IUserRepository Users { get; }
    ITimesheetRepository TimesheetEntries { get; }
    IMaterialRepository Materials { get; }
    IOrderRepository Orders { get; }
    IRepository<OrderItem> OrderItems { get; }
    ICommentRepository Comments { get; }
    IRepository<UserTag> UserTags { get; }
    IRepository<AuditLog> AuditLogs { get; }
    IRepository<ProjectState> ProjectStates { get; }
    IRepository<ProjectCity> ProjectCities { get; }
    IRepository<TechnicalTeam> TechnicalTeams { get; }
    IRepository<AplTeam> AplTeams { get; }
    IRepository<Sales> Sales { get; }
    IRepository<ProjectManager> ProjectManagers { get; }
    IRepository<Product> Products { get; }
    IRepository<InstallationTeam> InstallationTeams { get; }
    ITeamRepository Teams { get; }
    ITeamMemberRepository TeamMembers { get; }
    IRepository<RefreshToken> RefreshTokens { get; }

    Task<int> SaveChangesAsync();
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
}

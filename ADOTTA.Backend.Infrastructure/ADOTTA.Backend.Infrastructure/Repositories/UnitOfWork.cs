using ADOTTA.Backend.Core.Interfaces;
using ADOTTA.Backend.Core.Models;
using ADOTTA.Backend.Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Storage;

namespace ADOTTA.Backend.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ADOTTADbContext _context;
    private IDbContextTransaction? _transaction;

    public UnitOfWork(ADOTTADbContext context)
    {
        _context = context;
        
        // Initialize repositories
        Projects = new Repository<Project>(_context);
        Customers = new CustomerRepository(_context);
        Users = new UserRepository(_context);
        TimesheetEntries = new TimesheetRepository(_context);
        Materials = new MaterialRepository(_context);
        Orders = new OrderRepository(_context);
        OrderItems = new Repository<OrderItem>(_context);
        Comments = new CommentRepository(_context);
        UserTags = new Repository<UserTag>(_context);
        AuditLogs = new Repository<AuditLog>(_context);
        ProjectStates = new Repository<ProjectState>(_context);
        ProjectCities = new Repository<ProjectCity>(_context);
        TechnicalTeams = new Repository<TechnicalTeam>(_context);
        AplTeams = new Repository<AplTeam>(_context);
        Sales = new Repository<Sales>(_context);
        ProjectManagers = new Repository<ProjectManager>(_context);
        Products = new Repository<Product>(_context);
        InstallationTeams = new Repository<InstallationTeam>(_context);
        Teams = new TeamRepository(_context);
        TeamMembers = new TeamMemberRepository(_context);
        RefreshTokens = new Repository<RefreshToken>(_context);
    }

    public IRepository<Project> Projects { get; }
    public ICustomerRepository Customers { get; }
    public IUserRepository Users { get; }
    public ITimesheetRepository TimesheetEntries { get; }
    public IMaterialRepository Materials { get; }
    public IOrderRepository Orders { get; }
    public IRepository<OrderItem> OrderItems { get; }
    public ICommentRepository Comments { get; }
    public IRepository<UserTag> UserTags { get; }
    public IRepository<AuditLog> AuditLogs { get; }
    public IRepository<ProjectState> ProjectStates { get; }
    public IRepository<ProjectCity> ProjectCities { get; }
    public IRepository<TechnicalTeam> TechnicalTeams { get; }
    public IRepository<AplTeam> AplTeams { get; }
    public IRepository<Sales> Sales { get; }
    public IRepository<ProjectManager> ProjectManagers { get; }
    public IRepository<Product> Products { get; }
    public IRepository<InstallationTeam> InstallationTeams { get; }
    public ITeamRepository Teams { get; }
    public ITeamMemberRepository TeamMembers { get; }
    public IRepository<RefreshToken> RefreshTokens { get; }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public async Task BeginTransactionAsync()
    {
        _transaction = await _context.Database.BeginTransactionAsync();
    }

    public async Task CommitTransactionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.CommitAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task RollbackTransactionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
    }
}

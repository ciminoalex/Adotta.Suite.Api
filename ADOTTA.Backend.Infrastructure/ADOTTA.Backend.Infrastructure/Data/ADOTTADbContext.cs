using ADOTTA.Backend.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace ADOTTA.Backend.Infrastructure.Data;

public class ADOTTADbContext : DbContext
{
    public ADOTTADbContext(DbContextOptions<ADOTTADbContext> options) : base(options)
    {
    }

    // Main entities
    public DbSet<Project> Projects { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<TimesheetEntry> TimesheetEntries { get; set; }
    public DbSet<Material> Materials { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<Comment> Comments { get; set; }
    public DbSet<UserTag> UserTags { get; set; }
    public DbSet<AuditLog> AuditLogs { get; set; }

    // Project related entities
    public DbSet<ProjectComponent> ProjectComponents { get; set; }
    public DbSet<ProjectTask> Tasks { get; set; }
    public DbSet<Milestone> Milestones { get; set; }
    public DbSet<ProjectDocument> ProjectDocuments { get; set; }

    // Lookup entities
    public DbSet<ProjectState> ProjectStates { get; set; }
    public DbSet<ProjectCity> ProjectCities { get; set; }
    public DbSet<TechnicalTeam> TechnicalTeams { get; set; }
    public DbSet<AplTeam> AplTeams { get; set; }
    public DbSet<Sales> Sales { get; set; }
    public DbSet<ProjectManager> ProjectManagers { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<InstallationTeam> InstallationTeams { get; set; }

    // Team entities
    public DbSet<Team> Teams { get; set; }
    public DbSet<TeamMember> TeamMembers { get; set; }

    // Auth entities
    public DbSet<RefreshToken> RefreshTokens { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply all configurations
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ADOTTADbContext).Assembly);

        // Configure indexes
        ConfigureIndexes(modelBuilder);

        // Configure relationships
        ConfigureRelationships(modelBuilder);
    }

    private void ConfigureIndexes(ModelBuilder modelBuilder)
    {
        // Project indexes
        modelBuilder.Entity<Project>()
            .HasIndex(p => p.CommessaNumber)
            .IsUnique();

        // User indexes
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        // Customer indexes
        modelBuilder.Entity<Customer>()
            .HasIndex(c => c.Email);

        modelBuilder.Entity<Customer>()
            .HasIndex(c => c.VatNumber);

        // Material indexes
        modelBuilder.Entity<Material>()
            .HasIndex(m => m.Code)
            .IsUnique();

        // Order indexes
        modelBuilder.Entity<Order>()
            .HasIndex(o => o.OrderNumber)
            .IsUnique();

        // Timesheet indexes
        modelBuilder.Entity<TimesheetEntry>()
            .HasIndex(t => new { t.UserId, t.Date });

        // Comment indexes
        modelBuilder.Entity<Comment>()
            .HasIndex(c => new { c.EntityType, c.EntityId });

        // RefreshToken indexes
        modelBuilder.Entity<RefreshToken>()
            .HasIndex(rt => rt.Token);

        // Team indexes
        modelBuilder.Entity<Team>()
            .HasIndex(t => t.Code)
            .IsUnique();
    }

    private void ConfigureRelationships(ModelBuilder modelBuilder)
    {
        // Project relationships
        modelBuilder.Entity<Project>()
            .HasOne(p => p.Customer)
            .WithMany(c => c.Projects)
            .HasForeignKey(p => p.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Project>()
            .HasOne(p => p.State)
            .WithMany()
            .HasForeignKey(p => p.StateId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Project>()
            .HasOne(p => p.City)
            .WithMany()
            .HasForeignKey(p => p.CityId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Project>()
            .HasOne(p => p.TechnicalTeam)
            .WithMany()
            .HasForeignKey(p => p.TechnicalTeamId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Project>()
            .HasOne(p => p.AplTeam)
            .WithMany()
            .HasForeignKey(p => p.AplTeamId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Project>()
            .HasOne(p => p.Sales)
            .WithMany()
            .HasForeignKey(p => p.SalesId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Project>()
            .HasOne(p => p.ProjectManager)
            .WithMany()
            .HasForeignKey(p => p.ProjectManagerId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Project>()
            .HasOne(p => p.Product)
            .WithMany()
            .HasForeignKey(p => p.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Project>()
            .HasOne(p => p.InstallationTeam)
            .WithMany()
            .HasForeignKey(p => p.InstallationTeamId)
            .OnDelete(DeleteBehavior.Restrict);

        // Order relationships
        modelBuilder.Entity<Order>()
            .HasOne(o => o.Project)
            .WithMany(p => p.Orders)
            .HasForeignKey(o => o.ProjectId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Order>()
            .HasOne(o => o.Customer)
            .WithMany(c => c.Orders)
            .HasForeignKey(o => o.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<OrderItem>()
            .HasOne(oi => oi.Order)
            .WithMany(o => o.Items)
            .HasForeignKey(oi => oi.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<OrderItem>()
            .HasOne(oi => oi.Material)
            .WithMany(m => m.OrderItems)
            .HasForeignKey(oi => oi.MaterialId)
            .OnDelete(DeleteBehavior.Restrict);

        // Timesheet relationships
        modelBuilder.Entity<TimesheetEntry>()
            .HasOne(t => t.User)
            .WithMany(u => u.TimesheetEntries)
            .HasForeignKey(t => t.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<TimesheetEntry>()
            .HasOne(t => t.Project)
            .WithMany(p => p.TimesheetEntries)
            .HasForeignKey(t => t.ProjectId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<TimesheetEntry>()
            .HasOne(t => t.ApprovedByUser)
            .WithMany()
            .HasForeignKey(t => t.ApprovedBy)
            .OnDelete(DeleteBehavior.Restrict);

        // Comment relationships
        modelBuilder.Entity<Comment>()
            .HasOne(c => c.Author)
            .WithMany(u => u.Comments)
            .HasForeignKey(c => c.AuthorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Comment>()
            .HasOne(c => c.Parent)
            .WithMany(c => c.Replies)
            .HasForeignKey(c => c.ParentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<UserTag>()
            .HasOne(ut => ut.Comment)
            .WithMany(c => c.Tags)
            .HasForeignKey(ut => ut.CommentId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<UserTag>()
            .HasOne(ut => ut.User)
            .WithMany(u => u.UserTags)
            .HasForeignKey(ut => ut.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // AuditLog relationships
        modelBuilder.Entity<AuditLog>()
            .HasOne(al => al.Project)
            .WithMany(p => p.AuditLogs)
            .HasForeignKey(al => al.ProjectId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<AuditLog>()
            .HasOne(al => al.User)
            .WithMany(u => u.AuditLogs)
            .HasForeignKey(al => al.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Project components relationships
        modelBuilder.Entity<ProjectComponent>()
            .HasOne(pc => pc.Project)
            .WithMany(p => p.Components)
            .HasForeignKey(pc => pc.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ProjectTask>()
            .HasOne(t => t.Project)
            .WithMany(p => p.Tasks)
            .HasForeignKey(t => t.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ProjectTask>()
            .HasOne(t => t.AssignedToUser)
            .WithMany(u => u.AssignedTasks)
            .HasForeignKey(t => t.AssignedToUserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ProjectTask>()
            .HasOne(t => t.ParentTask)
            .WithMany(t => t.Subtasks)
            .HasForeignKey(t => t.ParentTaskId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Milestone>()
            .HasOne(m => m.Project)
            .WithMany(p => p.Milestones)
            .HasForeignKey(m => m.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ProjectDocument>()
            .HasOne(pd => pd.Project)
            .WithMany(p => p.Documents)
            .HasForeignKey(pd => pd.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ProjectDocument>()
            .HasOne(pd => pd.UploadedByUser)
            .WithMany(u => u.UploadedDocuments)
            .HasForeignKey(pd => pd.UploadedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Team relationships
        modelBuilder.Entity<TeamMember>()
            .HasOne(tm => tm.Team)
            .WithMany(t => t.Members)
            .HasForeignKey(tm => tm.TeamId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<TeamMember>()
            .HasOne(tm => tm.User)
            .WithMany(u => u.TeamMemberships)
            .HasForeignKey(tm => tm.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<User>()
            .HasOne(u => u.Team)
            .WithMany()
            .HasForeignKey(u => u.TeamId)
            .OnDelete(DeleteBehavior.Restrict);

        // RefreshToken relationships
        modelBuilder.Entity<RefreshToken>()
            .HasOne(rt => rt.User)
            .WithMany(u => u.RefreshTokens)
            .HasForeignKey(rt => rt.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // ProjectCity relationship
        modelBuilder.Entity<ProjectCity>()
            .HasOne(pc => pc.State)
            .WithMany(ps => ps.Cities)
            .HasForeignKey(pc => pc.StateId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

using ADOTTA.Backend.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ADOTTA.Backend.Infrastructure.Data.Configurations;

// Simplified configurations that work with existing models
public class SimplifiedProjectConfiguration : IEntityTypeConfiguration<Project>
{
    public void Configure(EntityTypeBuilder<Project> builder)
    {
        builder.ToTable("Projects");
        builder.HasKey(p => p.Id);
        
        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(200);
            
        builder.Property(p => p.CommessaNumber)
            .IsRequired()
            .HasMaxLength(50);
            
        builder.Property(p => p.Description)
            .HasMaxLength(1000);
            
        builder.Property(p => p.Budget)
            .HasColumnType("decimal(18,2)");
            
        builder.Property(p => p.ActualCost)
            .HasColumnType("decimal(18,2)");
            
        builder.Property(p => p.ProgressPercentage)
            .HasColumnType("decimal(5,2)");
            
        builder.Property(p => p.StartDate)
            .HasColumnType("date");
            
        builder.Property(p => p.EndDate)
            .HasColumnType("date");
            
        builder.Property(p => p.CreatedAt)
            .IsRequired()
            .HasColumnType("datetime2");
            
        builder.Property(p => p.UpdatedAt)
            .HasColumnType("datetime2");

        // Relationships
        builder.HasOne(p => p.Customer)
            .WithMany(c => c.Projects)
            .HasForeignKey(p => p.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        // Indexes
        builder.HasIndex(p => p.CommessaNumber)
            .IsUnique();
        builder.HasIndex(p => p.CustomerId);
        builder.HasIndex(p => p.CreatedAt);
    }
}

public class SimplifiedCustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("Customers");
        builder.HasKey(c => c.Id);
        
        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(200);
            
        builder.Property(c => c.Email)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(c => c.Phone)
            .HasMaxLength(20);
            
        builder.Property(c => c.VatNumber)
            .HasMaxLength(50);
            
        builder.Property(c => c.CompanyName)
            .HasMaxLength(200);
            
        builder.Property(c => c.ContactPerson)
            .HasMaxLength(100);
            
        builder.Property(c => c.CreatedAt)
            .IsRequired()
            .HasColumnType("datetime2");
            
        builder.Property(c => c.UpdatedAt)
            .HasColumnType("datetime2");

        // Relationships
        builder.HasMany(c => c.Projects)
            .WithOne(p => p.Customer)
            .HasForeignKey(p => p.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        // Indexes
        builder.HasIndex(c => c.Email);
        builder.HasIndex(c => c.VatNumber);
        builder.HasIndex(c => c.CompanyName);
    }
}

public class SimplifiedUserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");
        builder.HasKey(u => u.Id);
        
        builder.Property(u => u.Name)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(u => u.Email)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(u => u.PasswordHash)
            .IsRequired()
            .HasMaxLength(255);
            
        builder.Property(u => u.Role)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(50);
            
        builder.Property(u => u.Department)
            .HasMaxLength(100);
            
        builder.Property(u => u.Phone)
            .HasMaxLength(20);
            
        builder.Property(u => u.IsActive)
            .IsRequired()
            .HasDefaultValue(true);
            
        builder.Property(u => u.CreatedAt)
            .IsRequired()
            .HasColumnType("datetime2");
            
        builder.Property(u => u.LastLoginAt)
            .HasColumnType("datetime2");

        // Relationships
        builder.HasMany(u => u.TimesheetEntries)
            .WithOne(t => t.User)
            .HasForeignKey(t => t.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(u => u.Comments)
            .WithOne(c => c.Author)
            .HasForeignKey(c => c.AuthorId)
            .OnDelete(DeleteBehavior.Restrict);

        // Indexes
        builder.HasIndex(u => u.Email)
            .IsUnique();
        builder.HasIndex(u => u.Role);
        builder.HasIndex(u => u.Department);
        builder.HasIndex(u => u.IsActive);
    }
}

public class SimplifiedTimesheetConfiguration : IEntityTypeConfiguration<TimesheetEntry>
{
    public void Configure(EntityTypeBuilder<TimesheetEntry> builder)
    {
        builder.ToTable("TimesheetEntries");
        builder.HasKey(t => t.Id);
        
        builder.Property(t => t.Date)
            .IsRequired()
            .HasColumnType("date");
            
        builder.Property(t => t.Hours)
            .IsRequired()
            .HasColumnType("decimal(4,2)");
            
        builder.Property(t => t.Description)
            .IsRequired()
            .HasMaxLength(500);
            
        builder.Property(t => t.Category)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(50);
            
        builder.Property(t => t.IsApproved)
            .IsRequired()
            .HasDefaultValue(false);
            
        builder.Property(t => t.ApprovedAt)
            .HasColumnType("datetime2");
            
        builder.Property(t => t.CreatedAt)
            .IsRequired()
            .HasColumnType("datetime2");
            
        builder.Property(t => t.UpdatedAt)
            .HasColumnType("datetime2");

        // Relationships
        builder.HasOne(t => t.User)
            .WithMany(u => u.TimesheetEntries)
            .HasForeignKey(t => t.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(t => t.Project)
            .WithMany(p => p.TimesheetEntries)
            .HasForeignKey(t => t.ProjectId)
            .OnDelete(DeleteBehavior.Restrict);

        // Indexes
        builder.HasIndex(t => new { t.UserId, t.Date });
        builder.HasIndex(t => t.ProjectId);
        builder.HasIndex(t => t.Date);
        builder.HasIndex(t => t.Category);
        builder.HasIndex(t => t.IsApproved);
    }
}

public class SimplifiedMaterialConfiguration : IEntityTypeConfiguration<Material>
{
    public void Configure(EntityTypeBuilder<Material> builder)
    {
        builder.ToTable("Materials");
        builder.HasKey(m => m.Id);
        
        builder.Property(m => m.Name)
            .IsRequired()
            .HasMaxLength(200);
            
        builder.Property(m => m.Code)
            .IsRequired()
            .HasMaxLength(50);
            
        builder.Property(m => m.Description)
            .HasMaxLength(1000);
            
        builder.Property(m => m.Category)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(50);
            
        builder.Property(m => m.UnitPrice)
            .IsRequired()
            .HasColumnType("decimal(18,2)");
            
        builder.Property(m => m.StockQuantity)
            .IsRequired()
            .HasColumnType("decimal(10,2)");
            
        builder.Property(m => m.MinStockLevel)
            .IsRequired()
            .HasColumnType("decimal(10,2)");
            
        builder.Property(m => m.SupplierCode)
            .HasMaxLength(50);
            
        builder.Property(m => m.IsActive)
            .IsRequired()
            .HasDefaultValue(true);
            
        builder.Property(m => m.CreatedAt)
            .IsRequired()
            .HasColumnType("datetime2");
            
        builder.Property(m => m.UpdatedAt)
            .HasColumnType("datetime2");

        // Indexes
        builder.HasIndex(m => m.Code)
            .IsUnique();
        builder.HasIndex(m => m.Category);
        builder.HasIndex(m => m.SupplierCode);
        builder.HasIndex(m => m.IsActive);
    }
}

public class SimplifiedOrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("Orders");
        builder.HasKey(o => o.Id);
        
        builder.Property(o => o.OrderNumber)
            .IsRequired()
            .HasMaxLength(50);
            
        builder.Property(o => o.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(50);
            
        builder.Property(o => o.OrderDate)
            .IsRequired()
            .HasColumnType("date");
            
        builder.Property(o => o.TotalAmount)
            .HasColumnType("decimal(18,2)");
            
        builder.Property(o => o.Notes)
            .HasMaxLength(1000);
            
        builder.Property(o => o.CreatedAt)
            .IsRequired()
            .HasColumnType("datetime2");
            
        builder.Property(o => o.UpdatedAt)
            .HasColumnType("datetime2");

        // Relationships
        builder.HasOne(o => o.Customer)
            .WithMany(c => c.Orders)
            .HasForeignKey(o => o.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(o => o.Project)
            .WithMany(p => p.Orders)
            .HasForeignKey(o => o.ProjectId)
            .OnDelete(DeleteBehavior.Restrict);

        // Indexes
        builder.HasIndex(o => o.OrderNumber)
            .IsUnique();
        builder.HasIndex(o => o.Status);
        builder.HasIndex(o => o.CustomerId);
        builder.HasIndex(o => o.ProjectId);
        builder.HasIndex(o => o.OrderDate);
    }
}

public class SimplifiedCommentConfiguration : IEntityTypeConfiguration<Comment>
{
    public void Configure(EntityTypeBuilder<Comment> builder)
    {
        builder.ToTable("Comments");
        builder.HasKey(c => c.Id);
        
        builder.Property(c => c.Content)
            .IsRequired()
            .HasMaxLength(2000);
            
        builder.Property(c => c.EntityType)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(c => c.EntityId)
            .IsRequired();
            
        builder.Property(c => c.CreatedAt)
            .IsRequired()
            .HasColumnType("datetime2");
            
        builder.Property(c => c.UpdatedAt)
            .HasColumnType("datetime2");

        // Relationships
        builder.HasOne(c => c.Author)
            .WithMany(u => u.Comments)
            .HasForeignKey(c => c.AuthorId)
            .OnDelete(DeleteBehavior.Restrict);

        // Indexes
        builder.HasIndex(c => new { c.EntityType, c.EntityId });
        builder.HasIndex(c => c.AuthorId);
        builder.HasIndex(c => c.CreatedAt);
    }
}

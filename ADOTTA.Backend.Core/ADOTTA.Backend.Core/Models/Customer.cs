namespace ADOTTA.Backend.Core.Models;

public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? CompanyName { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? VatNumber { get; set; }
    public string? FiscalCode { get; set; }
    public string? ContactPerson { get; set; }
    public string? Notes { get; set; }
    
    // Address come embedded object
    public string? AddressStreet { get; set; }
    public string? AddressCity { get; set; }
    public string? AddressPostalCode { get; set; }
    public string? AddressProvince { get; set; }
    public string? AddressCountry { get; set; }
    
    public int? TotalProjects { get; set; }
    public decimal? TotalRevenue { get; set; }
    
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    
    // Navigation properties
    public ICollection<Project> Projects { get; set; } = new List<Project>();
    public ICollection<Order> Orders { get; set; } = new List<Order>();
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
}

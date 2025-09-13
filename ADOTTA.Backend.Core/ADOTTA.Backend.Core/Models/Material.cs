using ADOTTA.Backend.Shared.Enums;

namespace ADOTTA.Backend.Core.Models;

public class Material
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public MaterialCategory Category { get; set; }
    public string? Unit { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal StockQuantity { get; set; }
    public decimal MinStockLevel { get; set; }
    public string? Supplier { get; set; }
    public string? SupplierCode { get; set; }
    public int LeadTime { get; set; } // giorni
    public string? Location { get; set; }
    public string? Notes { get; set; }
    public bool IsActive { get; set; }
    
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    
    // Navigation properties
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}

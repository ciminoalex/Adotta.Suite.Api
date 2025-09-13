using System.ComponentModel.DataAnnotations;

namespace ADOTTA.Backend.Shared.DTOs.Materials;

public class MaterialDto
{
    public int Id { get; set; }
    
    [Required]
    public string Code { get; set; } = string.Empty;
    
    [Required]
    public string Name { get; set; } = string.Empty;
    
    public string? Description { get; set; }
    
    public string Category { get; set; } = string.Empty;
    
    public string? Unit { get; set; }
    
    [Range(0, double.MaxValue)]
    public decimal UnitPrice { get; set; }
    
    [Range(0, double.MaxValue)]
    public decimal StockQuantity { get; set; }
    
    [Range(0, double.MaxValue)]
    public decimal MinStockLevel { get; set; }
    
    public string? Supplier { get; set; }
    
    public string? SupplierCode { get; set; }
    
    public int LeadTime { get; set; } // giorni
    
    public string? Location { get; set; }
    
    public string? Notes { get; set; }
    
    public bool IsActive { get; set; }
    
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class CreateMaterialDto
{
    [Required]
    public string Code { get; set; } = string.Empty;
    
    [Required]
    public string Name { get; set; } = string.Empty;
    
    public string? Description { get; set; }
    
    [Required]
    public string Category { get; set; } = string.Empty;
    
    public string? Unit { get; set; }
    
    [Range(0, double.MaxValue)]
    public decimal UnitPrice { get; set; }
    
    [Range(0, double.MaxValue)]
    public decimal StockQuantity { get; set; }
    
    [Range(0, double.MaxValue)]
    public decimal MinStockLevel { get; set; }
    
    public string? Supplier { get; set; }
    
    public string? SupplierCode { get; set; }
    
    public int LeadTime { get; set; } = 0;
    
    public string? Location { get; set; }
    
    public string? Notes { get; set; }
    
    public bool IsActive { get; set; } = true;
}

public class UpdateMaterialDto : CreateMaterialDto
{
    public int Id { get; set; }
}

public class UpdateStockDto
{
    [Required]
    public int Id { get; set; }
    
    [Required]
    [Range(0, double.MaxValue)]
    public decimal StockQuantity { get; set; }
    
    public string? Notes { get; set; }
}

public class MaterialSearchDto
{
    public string? SearchTerm { get; set; }
    public string? Category { get; set; }
    public string? Supplier { get; set; }
    public bool? IsActive { get; set; }
    public bool? LowStock { get; set; }
}

public class LowStockMaterialDto
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal StockQuantity { get; set; }
    public decimal MinStockLevel { get; set; }
    public decimal Shortage { get; set; }
    public string? Supplier { get; set; }
    public int LeadTime { get; set; }
}

using System.ComponentModel.DataAnnotations;

namespace ADOTTA.Backend.Shared.DTOs.Orders;

public class OrderDto
{
    public int Id { get; set; }
    
    [Required]
    public string OrderNumber { get; set; } = string.Empty;
    
    [Required]
    public int ProjectId { get; set; }
    public string? ProjectName { get; set; }
    
    [Required]
    public int CustomerId { get; set; }
    public string? CustomerName { get; set; }
    
    [Required]
    public DateTime OrderDate { get; set; }
    
    public DateTime? DeliveryDate { get; set; }
    
    public string Status { get; set; } = string.Empty;
    
    [Range(0, double.MaxValue)]
    public decimal TotalAmount { get; set; }
    
    public string? Notes { get; set; }
    
    public string? CreatedBy { get; set; }
    
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    
    public List<OrderItemDto> Items { get; set; } = new();
}

public class OrderItemDto
{
    public int Id { get; set; }
    
    public int OrderId { get; set; }
    
    [Required]
    public int MaterialId { get; set; }
    public string? MaterialName { get; set; }
    public string? MaterialCode { get; set; }
    
    [Required]
    [Range(0, double.MaxValue)]
    public decimal Quantity { get; set; }
    
    [Range(0, double.MaxValue)]
    public decimal UnitPrice { get; set; }
    
    [Range(0, double.MaxValue)]
    public decimal TotalPrice { get; set; }
    
    public decimal? DeliveredQuantity { get; set; }
    
    public decimal? RemainingQuantity { get; set; }
}

public class CreateOrderDto
{
    [Required]
    public string OrderNumber { get; set; } = string.Empty;
    
    [Required]
    public int ProjectId { get; set; }
    
    [Required]
    public int CustomerId { get; set; }
    
    [Required]
    public DateTime OrderDate { get; set; }
    
    public DateTime? DeliveryDate { get; set; }
    
    [Required]
    public string Status { get; set; } = string.Empty;
    
    public string? Notes { get; set; }
    
    [Required]
    public List<CreateOrderItemDto> Items { get; set; } = new();
}

public class CreateOrderItemDto
{
    [Required]
    public int MaterialId { get; set; }
    
    [Required]
    [Range(0, double.MaxValue)]
    public decimal Quantity { get; set; }
    
    [Range(0, double.MaxValue)]
    public decimal UnitPrice { get; set; }
}

public class UpdateOrderDto : CreateOrderDto
{
    public int Id { get; set; }
}

public class OrderSearchDto
{
    public string? SearchTerm { get; set; }
    public string? Status { get; set; }
    public int? ProjectId { get; set; }
    public int? CustomerId { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? CreatedBy { get; set; }
}

public class OrderStatusDto
{
    [Required]
    public int Id { get; set; }
    
    [Required]
    public string Status { get; set; } = string.Empty;
    
    public string? Notes { get; set; }
}

using System.ComponentModel.DataAnnotations;

namespace ADOTTA.Backend.Shared.DTOs.Customers;

public class CustomerDto
{
    public int Id { get; set; }
    
    [Required]
    public string Name { get; set; } = string.Empty;
    
    public string? CompanyName { get; set; }
    
    [EmailAddress]
    public string? Email { get; set; }
    
    public string? Phone { get; set; }
    
    public string? VatNumber { get; set; }
    
    public string? FiscalCode { get; set; }
    
    public string? ContactPerson { get; set; }
    
    public string? Notes { get; set; }
    
    // Address fields
    public string? AddressStreet { get; set; }
    public string? AddressCity { get; set; }
    public string? AddressPostalCode { get; set; }
    public string? AddressProvince { get; set; }
    public string? AddressCountry { get; set; }
    
    public int? TotalProjects { get; set; }
    public decimal? TotalRevenue { get; set; }
    
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class CreateCustomerDto
{
    [Required]
    public string Name { get; set; } = string.Empty;
    
    public string? CompanyName { get; set; }
    
    [EmailAddress]
    public string? Email { get; set; }
    
    public string? Phone { get; set; }
    
    public string? VatNumber { get; set; }
    
    public string? FiscalCode { get; set; }
    
    public string? ContactPerson { get; set; }
    
    public string? Notes { get; set; }
    
    // Address fields
    public string? AddressStreet { get; set; }
    public string? AddressCity { get; set; }
    public string? AddressPostalCode { get; set; }
    public string? AddressProvince { get; set; }
    public string? AddressCountry { get; set; }
}

public class UpdateCustomerDto : CreateCustomerDto
{
    public int Id { get; set; }
}

public class CustomerSearchDto
{
    public string? SearchTerm { get; set; }
    public string? CompanyName { get; set; }
    public string? ContactPerson { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? VatNumber { get; set; }
}

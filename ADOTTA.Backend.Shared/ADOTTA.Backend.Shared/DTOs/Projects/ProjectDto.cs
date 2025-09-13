using System.ComponentModel.DataAnnotations;

namespace ADOTTA.Backend.Shared.DTOs.Projects;

public class ProjectDto
{
    public int Id { get; set; }
    
    [Required]
    public string CommessaNumber { get; set; } = string.Empty;
    
    [Required]
    public string Name { get; set; } = string.Empty;
    
    public string? Code { get; set; }
    
    [Required]
    public int CustomerId { get; set; }
    
    public string? CustomerName { get; set; }
    
    public int StateId { get; set; }
    public string? StateName { get; set; }
    
    public int CityId { get; set; }
    public string? CityName { get; set; }
    
    [Required]
    public int TechnicalTeamId { get; set; }
    public string? TechnicalTeamName { get; set; }
    
    [Required]
    public int AplTeamId { get; set; }
    public string? AplTeamName { get; set; }
    
    public int? SalesId { get; set; }
    public string? SalesName { get; set; }
    
    public int? ProjectManagerId { get; set; }
    public string? ProjectManagerName { get; set; }
    
    [Required]
    public int ProductId { get; set; }
    public string? ProductName { get; set; }
    
    [Required]
    public int InstallationTeamId { get; set; }
    public string? InstallationTeamName { get; set; }
    
    [Required]
    public DateTime InstallationStartDate { get; set; }
    
    [Required]
    public DateTime InstallationEndDate { get; set; }
    
    [Required]
    [Range(0, double.MaxValue)]
    public decimal LinearFootQuantity { get; set; }
    
    [Required]
    [Range(0, double.MaxValue)]
    public decimal SquareMetersQuantity { get; set; }
    
    [Required]
    [Range(0, 100)]
    public int ProgressPercentage { get; set; }
    
    // Legacy fields
    public string? LocationCity { get; set; }
    public string? LocationCountry { get; set; }
    public string? GlobalStatus { get; set; }
    public int? CountdownWeeks { get; set; }
    public string? Description { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public decimal? Budget { get; set; }
    public decimal? ActualCost { get; set; }
    public int? Progress { get; set; }
    public string? Notes { get; set; }
    
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class CreateProjectDto
{
    [Required]
    public string CommessaNumber { get; set; } = string.Empty;
    
    [Required]
    public string Name { get; set; } = string.Empty;
    
    public string? Code { get; set; }
    
    [Required]
    public int CustomerId { get; set; }
    
    public int StateId { get; set; }
    public int CityId { get; set; }
    
    [Required]
    public int TechnicalTeamId { get; set; }
    
    [Required]
    public int AplTeamId { get; set; }
    
    public int? SalesId { get; set; }
    public int? ProjectManagerId { get; set; }
    
    [Required]
    public int ProductId { get; set; }
    
    [Required]
    public int InstallationTeamId { get; set; }
    
    [Required]
    public DateTime InstallationStartDate { get; set; }
    
    [Required]
    public DateTime InstallationEndDate { get; set; }
    
    [Required]
    [Range(0, double.MaxValue)]
    public decimal LinearFootQuantity { get; set; }
    
    [Required]
    [Range(0, double.MaxValue)]
    public decimal SquareMetersQuantity { get; set; }
    
    [Required]
    [Range(0, 100)]
    public int ProgressPercentage { get; set; }
    
    // Legacy fields
    public string? LocationCity { get; set; }
    public string? LocationCountry { get; set; }
    public string? GlobalStatus { get; set; }
    public int? CountdownWeeks { get; set; }
    public string? Description { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public decimal? Budget { get; set; }
    public decimal? ActualCost { get; set; }
    public int? Progress { get; set; }
    public string? Notes { get; set; }
}

public class UpdateProjectDto : CreateProjectDto
{
    public int Id { get; set; }
}

public class ProjectProgressDto
{
    [Required]
    public int Id { get; set; }
    
    [Required]
    [Range(0, 100)]
    public int ProgressPercentage { get; set; }
    
    public string? Notes { get; set; }
}

public class ProjectStatusDto
{
    [Required]
    public int Id { get; set; }
    
    [Required]
    public string GlobalStatus { get; set; } = string.Empty;
    
    public string? Notes { get; set; }
}

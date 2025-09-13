using System.ComponentModel.DataAnnotations;

namespace ADOTTA.Backend.Shared.DTOs.Teams;

public class TeamDto
{
    public int Id { get; set; }
    
    [Required]
    public string Name { get; set; } = string.Empty;
    
    public string? Code { get; set; }
    
    public string? Description { get; set; }
    
    public bool IsActive { get; set; }
    
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    
    public List<TeamMemberDto> Members { get; set; } = new();
}

public class TeamMemberDto
{
    public int Id { get; set; }
    
    public int TeamId { get; set; }
    
    [Required]
    public int UserId { get; set; }
    public string? UserName { get; set; }
    public string? UserEmail { get; set; }
    
    public string Role { get; set; } = string.Empty;
    
    public DateTime JoinedAt { get; set; }
    
    public bool IsActive { get; set; }
}

public class CreateTeamDto
{
    [Required]
    public string Name { get; set; } = string.Empty;
    
    public string? Code { get; set; }
    
    public string? Description { get; set; }
    
    public bool IsActive { get; set; } = true;
}

public class UpdateTeamDto : CreateTeamDto
{
    public int Id { get; set; }
}

public class AddTeamMemberDto
{
    [Required]
    public int TeamId { get; set; }
    
    [Required]
    public int UserId { get; set; }
    
    [Required]
    public string Role { get; set; } = string.Empty;
}

public class UpdateTeamMemberDto
{
    [Required]
    public int Id { get; set; }
    
    [Required]
    public string Role { get; set; } = string.Empty;
    
    public bool IsActive { get; set; }
}

public class TeamSearchDto
{
    public string? SearchTerm { get; set; }
    public string? Code { get; set; }
    public bool? IsActive { get; set; }
}

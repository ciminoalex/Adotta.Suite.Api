using System.ComponentModel.DataAnnotations;

namespace ADOTTA.Backend.Shared.DTOs.Users;

public class UserDto
{
    public int Id { get; set; }
    
    [Required]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
    
    public string Role { get; set; } = string.Empty;
    
    public string? Avatar { get; set; }
    
    public bool IsActive { get; set; }
    
    public int? TeamId { get; set; }
    public string? TeamName { get; set; }
    
    public string? Phone { get; set; }
    
    public string? Department { get; set; }
    
    public string? Position { get; set; }
    
    public string? Bio { get; set; }
    
    public DateTime CreatedAt { get; set; }
    public DateTime? LastLoginAt { get; set; }
}

public class CreateUserDto
{
    [Required]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
    
    [Required]
    [MinLength(6)]
    public string Password { get; set; } = string.Empty;
    
    [Required]
    public string Role { get; set; } = string.Empty;
    
    public string? Avatar { get; set; }
    
    public bool IsActive { get; set; } = true;
    
    public int? TeamId { get; set; }
    
    public string? Phone { get; set; }
    
    public string? Department { get; set; }
    
    public string? Position { get; set; }
    
    public string? Bio { get; set; }
}

public class UpdateUserDto
{
    public int Id { get; set; }
    
    [Required]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
    
    public string? Password { get; set; }
    
    [Required]
    public string Role { get; set; } = string.Empty;
    
    public string? Avatar { get; set; }
    
    public bool IsActive { get; set; }
    
    public int? TeamId { get; set; }
    
    public string? Phone { get; set; }
    
    public string? Department { get; set; }
    
    public string? Position { get; set; }
    
    public string? Bio { get; set; }
}

public class UserProfileDto
{
    public int Id { get; set; }
    
    [Required]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
    
    public string? Avatar { get; set; }
    
    public string? Phone { get; set; }
    
    public string? Department { get; set; }
    
    public string? Position { get; set; }
    
    public string? Bio { get; set; }
}

public class UserSearchDto
{
    public string? SearchTerm { get; set; }
    public string? Role { get; set; }
    public string? Department { get; set; }
    public int? TeamId { get; set; }
    public bool? IsActive { get; set; }
}

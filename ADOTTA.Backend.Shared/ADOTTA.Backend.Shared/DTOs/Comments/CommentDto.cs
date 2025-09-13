using System.ComponentModel.DataAnnotations;

namespace ADOTTA.Backend.Shared.DTOs.Comments;

public class CommentDto
{
    public int Id { get; set; }
    
    [Required]
    public string EntityType { get; set; } = string.Empty; // project, customer, order, material
    
    [Required]
    public int EntityId { get; set; }
    
    [Required]
    public string Content { get; set; } = string.Empty;
    
    [Required]
    public int AuthorId { get; set; }
    public string? AuthorName { get; set; }
    public string? AuthorEmail { get; set; }
    
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    
    public bool IsEdited { get; set; }
    
    public int? ParentId { get; set; }
    
    public List<UserTagDto> Tags { get; set; } = new();
    public List<CommentDto> Replies { get; set; } = new();
}

public class UserTagDto
{
    public int Id { get; set; }
    
    public int CommentId { get; set; }
    
    [Required]
    public int UserId { get; set; }
    public string? UserName { get; set; }
    public string? UserEmail { get; set; }
    
    public bool IsNotified { get; set; }
    
    public DateTime? NotifiedAt { get; set; }
}

public class CreateCommentDto
{
    [Required]
    public string EntityType { get; set; } = string.Empty;
    
    [Required]
    public int EntityId { get; set; }
    
    [Required]
    public string Content { get; set; } = string.Empty;
    
    [Required]
    public int AuthorId { get; set; }
    
    public int? ParentId { get; set; }
    
    public List<int> TaggedUserIds { get; set; } = new();
}

public class UpdateCommentDto
{
    [Required]
    public int Id { get; set; }
    
    [Required]
    public string Content { get; set; } = string.Empty;
}

public class CommentSearchDto
{
    public string? EntityType { get; set; }
    public int? EntityId { get; set; }
    public int? AuthorId { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public bool? HasReplies { get; set; }
}

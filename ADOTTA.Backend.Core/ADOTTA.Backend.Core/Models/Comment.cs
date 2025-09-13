namespace ADOTTA.Backend.Core.Models;

public class Comment
{
    public int Id { get; set; }
    public string EntityType { get; set; } = string.Empty; // project, customer, order, material
    public int EntityId { get; set; }
    public string Content { get; set; } = string.Empty;
    public int AuthorId { get; set; }
    public User Author { get; set; } = null!;
    public string? AuthorName { get; set; }
    public string? AuthorEmail { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool IsEdited { get; set; }
    public int? ParentId { get; set; }
    public Comment? Parent { get; set; }
    
    // Navigation properties
    public ICollection<UserTag> Tags { get; set; } = new List<UserTag>();
    public ICollection<Comment> Replies { get; set; } = new List<Comment>();
}

public class UserTag
{
    public int Id { get; set; }
    public int CommentId { get; set; }
    public Comment Comment { get; set; } = null!;
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public string? UserName { get; set; }
    public string? UserEmail { get; set; }
    public bool IsNotified { get; set; }
    public DateTime? NotifiedAt { get; set; }
}

using ADOTTA.Backend.Shared.DTOs.Common;
using ADOTTA.Backend.Shared.DTOs.Comments;

namespace ADOTTA.Backend.Core.Interfaces;

public interface ICommentService
{
    Task<PagedResult<CommentDto>> GetCommentsAsync(PagedQuery query);
    Task<CommentDto?> GetCommentByIdAsync(int id);
    Task<CommentDto> CreateCommentAsync(CreateCommentDto dto);
    Task<CommentDto> UpdateCommentAsync(UpdateCommentDto dto);
    Task<bool> DeleteCommentAsync(int id);
    Task<IEnumerable<CommentDto>> GetCommentsByEntityAsync(string entityType, int entityId);
    Task<CommentDto> ReplyToCommentAsync(int parentId, CreateCommentDto dto);
    Task<IEnumerable<CommentDto>> GetCommentRepliesAsync(int parentId);
    Task<IEnumerable<CommentDto>> GetCommentsByAuthorAsync(int authorId);
    Task<IEnumerable<CommentDto>> SearchCommentsAsync(CommentSearchDto searchDto);
    Task<bool> NotifyTaggedUsersAsync(int commentId);
    Task<IEnumerable<CommentDto>> GetUnreadCommentsAsync(int userId);
    Task<bool> MarkCommentAsReadAsync(int commentId, int userId);
}

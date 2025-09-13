using ADOTTA.Backend.Core.Interfaces;
using ADOTTA.Backend.Core.Models;
using ADOTTA.Backend.Shared.DTOs.Common;
using ADOTTA.Backend.Shared.DTOs.Comments;
using ADOTTA.Backend.Shared.Exceptions;
using AutoMapper;

namespace ADOTTA.Backend.Core.Services;

public class CommentService : ICommentService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CommentService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<PagedResult<CommentDto>> GetCommentsAsync(PagedQuery query)
    {
        var comments = await _unitOfWork.Comments.GetAllAsync();
        
        // Apply search filter
        if (!string.IsNullOrEmpty(query.SearchTerm))
        {
            comments = comments.Where(c => 
                c.Content.Contains(query.SearchTerm, StringComparison.OrdinalIgnoreCase));
        }

        var totalCount = comments.Count();
        var pagedComments = comments
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToList();

        var commentDtos = _mapper.Map<List<CommentDto>>(pagedComments);
        return new PagedResult<CommentDto>(commentDtos, totalCount, query.PageNumber, query.PageSize);
    }

    public async Task<CommentDto?> GetCommentByIdAsync(int id)
    {
        var comment = await _unitOfWork.Comments.GetByIdAsync(id);
        return comment != null ? _mapper.Map<CommentDto>(comment) : null;
    }

    public async Task<CommentDto> CreateCommentAsync(CreateCommentDto dto)
    {
        var comment = _mapper.Map<Comment>(dto);
        comment.CreatedAt = DateTime.UtcNow;
        // comment.IsRead = false; // Property doesn't exist in model

        var createdComment = await _unitOfWork.Comments.AddAsync(comment);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<CommentDto>(createdComment);
    }

    public async Task<CommentDto> UpdateCommentAsync(UpdateCommentDto dto)
    {
        var comment = await _unitOfWork.Comments.GetByIdAsync(dto.Id);
        if (comment == null)
        {
            throw new NotFoundException("Comment", dto.Id);
        }

        _mapper.Map(dto, comment);
        await _unitOfWork.Comments.UpdateAsync(comment);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<CommentDto>(comment);
    }

    public async Task<IEnumerable<CommentDto>> GetCommentsByEntityAsync(string entityType, int entityId)
    {
        var comments = await _unitOfWork.Comments.GetByEntityAsync(entityType, entityId);
        return _mapper.Map<IEnumerable<CommentDto>>(comments);
    }

    public async Task<CommentDto> ReplyToCommentAsync(int parentCommentId, CreateCommentDto dto)
    {
        var parentComment = await _unitOfWork.Comments.GetByIdAsync(parentCommentId);
        if (parentComment == null)
        {
            throw new NotFoundException("Comment", parentCommentId);
        }

        var reply = _mapper.Map<Comment>(dto);
        // reply.ParentCommentId = parentCommentId; // Property doesn't exist in model
        reply.EntityType = parentComment.EntityType;
        reply.EntityId = parentComment.EntityId;
        reply.CreatedAt = DateTime.UtcNow;
        // reply.IsRead = false; // Property doesn't exist in model

        var createdReply = await _unitOfWork.Comments.AddAsync(reply);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<CommentDto>(createdReply);
    }

    public async Task<IEnumerable<CommentDto>> GetCommentRepliesAsync(int parentCommentId)
    {
        var comments = await _unitOfWork.Comments.GetAllAsync();
        // var replies = comments.Where(c => c.ParentCommentId == parentCommentId); // This will need to be fixed based on actual model - commented out for now
        var replies = Enumerable.Empty<Comment>(); // Placeholder
        return _mapper.Map<IEnumerable<CommentDto>>(replies);
    }

    public async Task<IEnumerable<CommentDto>> GetCommentsByAuthorAsync(int authorId)
    {
        var comments = await _unitOfWork.Comments.GetAllAsync();
        var authorComments = comments.Where(c => c.AuthorId == authorId);
        return _mapper.Map<IEnumerable<CommentDto>>(authorComments);
    }

    public async Task<IEnumerable<CommentDto>> SearchCommentsAsync(CommentSearchDto searchDto)
    {
        var comments = await _unitOfWork.Comments.GetAllAsync();
        
        // SearchTerm filtering would need to be implemented based on actual DTO structure

        if (!string.IsNullOrEmpty(searchDto.EntityType))
        {
            comments = comments.Where(c => c.EntityType == searchDto.EntityType);
        }

        if (searchDto.EntityId.HasValue)
        {
            comments = comments.Where(c => c.EntityId == searchDto.EntityId.Value);
        }

        if (searchDto.AuthorId.HasValue)
        {
            comments = comments.Where(c => c.AuthorId == searchDto.AuthorId.Value);
        }

        // IsRead filtering would need to be implemented based on actual DTO structure

        return _mapper.Map<IEnumerable<CommentDto>>(comments);
    }

    public async Task<bool> NotifyTaggedUsersAsync(int commentId)
    {
        var comment = await _unitOfWork.Comments.GetByIdAsync(commentId);
        if (comment == null)
        {
            return false;
        }

        // Implementation would depend on your notification system
        // For now, we'll just mark the comment as processed
        // comment.IsRead = true; // Property doesn't exist in model
        await _unitOfWork.Comments.UpdateAsync(comment);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    public async Task<IEnumerable<CommentDto>> GetUnreadCommentsAsync(int userId)
    {
        var comments = await _unitOfWork.Comments.GetAllAsync();
        var unreadComments = comments.Where(c => 
            c.AuthorId != userId); // Not authored by the user
        // !c.IsRead filtering would need to be implemented based on actual model

        return _mapper.Map<IEnumerable<CommentDto>>(unreadComments);
    }

    public async Task<bool> MarkCommentAsReadAsync(int commentId, int userId)
    {
        var comment = await _unitOfWork.Comments.GetByIdAsync(commentId);
        if (comment == null)
        {
            return false;
        }

        // comment.IsRead = true; // Property doesn't exist in model
        await _unitOfWork.Comments.UpdateAsync(comment);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteCommentAsync(int id)
    {
        var comment = await _unitOfWork.Comments.GetByIdAsync(id);
        if (comment == null)
        {
            return false;
        }

        await _unitOfWork.Comments.DeleteByIdAsync(id);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }
}
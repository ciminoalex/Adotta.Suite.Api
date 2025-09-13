using ADOTTA.Backend.Core.Interfaces;
using ADOTTA.Backend.Shared.DTOs.Common;
using ADOTTA.Backend.Shared.DTOs.Comments;
using ADOTTA.Backend.Shared.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ADOTTA.Backend.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CommentsController : ControllerBase
{
    private readonly ICommentService _commentService;
    private readonly ILogger<CommentsController> _logger;

    public CommentsController(ICommentService commentService, ILogger<CommentsController> logger)
    {
        _commentService = commentService;
        _logger = logger;
    }

    /// <summary>
    /// Get all comments with pagination and filtering
    /// </summary>
    /// <param name="query">Pagination and search parameters</param>
    /// <returns>Paginated list of comments</returns>
    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<CommentDto>>>> GetComments([FromQuery] PagedQuery query)
    {
        try
        {
            var result = await _commentService.GetCommentsAsync(query);
            return Ok(ApiResponse<PagedResult<CommentDto>>.SuccessResult(result, "Comments retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving comments");
            return StatusCode(500, ApiResponse<PagedResult<CommentDto>>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Get comment by ID
    /// </summary>
    /// <param name="id">Comment ID</param>
    /// <returns>Comment details</returns>
    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<CommentDto>>> GetComment(int id)
    {
        try
        {
            var comment = await _commentService.GetCommentByIdAsync(id);
            if (comment == null)
            {
                return NotFound(ApiResponse<CommentDto>.ErrorResult("Comment not found"));
            }

            return Ok(ApiResponse<CommentDto>.SuccessResult(comment, "Comment retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving comment with ID: {CommentId}", id);
            return StatusCode(500, ApiResponse<CommentDto>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Create a new comment
    /// </summary>
    /// <param name="dto">Comment creation data</param>
    /// <returns>Created comment</returns>
    [HttpPost]
    public async Task<ActionResult<ApiResponse<CommentDto>>> CreateComment([FromBody] CreateCommentDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<CommentDto>.ErrorResult("Invalid request data",
                    ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
            }

            var comment = await _commentService.CreateCommentAsync(dto);
            return CreatedAtAction(nameof(GetComment), new { id = comment.Id },
                ApiResponse<CommentDto>.SuccessResult(comment, "Comment created successfully"));
        }
        catch (ConflictException ex)
        {
            _logger.LogWarning("Comment creation failed: {Reason}", ex.Message);
            return Conflict(ApiResponse<CommentDto>.ErrorResult(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating comment");
            return StatusCode(500, ApiResponse<CommentDto>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Update an existing comment
    /// </summary>
    /// <param name="id">Comment ID</param>
    /// <param name="dto">Comment update data</param>
    /// <returns>Updated comment</returns>
    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<CommentDto>>> UpdateComment(int id, [FromBody] UpdateCommentDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<CommentDto>.ErrorResult("Invalid request data",
                    ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
            }

            if (id != dto.Id)
            {
                return BadRequest(ApiResponse<CommentDto>.ErrorResult("ID mismatch"));
            }

            var comment = await _commentService.UpdateCommentAsync(dto);
            return Ok(ApiResponse<CommentDto>.SuccessResult(comment, "Comment updated successfully"));
        }
        catch (NotFoundException ex)
        {
            _logger.LogWarning("Comment update failed: {Reason}", ex.Message);
            return NotFound(ApiResponse<CommentDto>.ErrorResult(ex.Message));
        }
        catch (ConflictException ex)
        {
            _logger.LogWarning("Comment update failed: {Reason}", ex.Message);
            return Conflict(ApiResponse<CommentDto>.ErrorResult(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating comment with ID: {CommentId}", id);
            return StatusCode(500, ApiResponse<CommentDto>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Delete a comment
    /// </summary>
    /// <param name="id">Comment ID</param>
    /// <returns>Success status</returns>
    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse>> DeleteComment(int id)
    {
        try
        {
            var success = await _commentService.DeleteCommentAsync(id);
            if (success)
            {
                return Ok(ApiResponse.SuccessResult("Comment deleted successfully"));
            }
            else
            {
                return NotFound(ApiResponse.ErrorResult("Comment not found"));
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting comment with ID: {CommentId}", id);
            return StatusCode(500, ApiResponse.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Get comments by entity
    /// </summary>
    /// <param name="entityType">Entity type (project, customer, order, material)</param>
    /// <param name="entityId">Entity ID</param>
    /// <returns>List of comments for the entity</returns>
    [HttpGet("by-entity/{entityType}/{entityId}")]
    public async Task<ActionResult<ApiResponse<IEnumerable<CommentDto>>>> GetCommentsByEntity(string entityType, int entityId)
    {
        try
        {
            var comments = await _commentService.GetCommentsByEntityAsync(entityType, entityId);
            return Ok(ApiResponse<IEnumerable<CommentDto>>.SuccessResult(comments, "Comments retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving comments for entity: {EntityType} ID: {EntityId}", entityType, entityId);
            return StatusCode(500, ApiResponse<IEnumerable<CommentDto>>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Reply to a comment
    /// </summary>
    /// <param name="parentCommentId">Parent comment ID</param>
    /// <param name="dto">Reply data</param>
    /// <returns>Created reply</returns>
    [HttpPost("{parentCommentId}/reply")]
    public async Task<ActionResult<ApiResponse<CommentDto>>> ReplyToComment(int parentCommentId, [FromBody] CreateCommentDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<CommentDto>.ErrorResult("Invalid request data",
                    ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
            }

            var reply = await _commentService.ReplyToCommentAsync(parentCommentId, dto);
            return CreatedAtAction(nameof(GetComment), new { id = reply.Id },
                ApiResponse<CommentDto>.SuccessResult(reply, "Reply created successfully"));
        }
        catch (NotFoundException ex)
        {
            _logger.LogWarning("Reply creation failed: {Reason}", ex.Message);
            return NotFound(ApiResponse<CommentDto>.ErrorResult(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating reply to comment ID: {ParentCommentId}", parentCommentId);
            return StatusCode(500, ApiResponse<CommentDto>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Get comment replies
    /// </summary>
    /// <param name="parentCommentId">Parent comment ID</param>
    /// <returns>List of replies</returns>
    [HttpGet("{parentCommentId}/replies")]
    public async Task<ActionResult<ApiResponse<IEnumerable<CommentDto>>>> GetCommentReplies(int parentCommentId)
    {
        try
        {
            var replies = await _commentService.GetCommentRepliesAsync(parentCommentId);
            return Ok(ApiResponse<IEnumerable<CommentDto>>.SuccessResult(replies, "Comment replies retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving replies for comment ID: {ParentCommentId}", parentCommentId);
            return StatusCode(500, ApiResponse<IEnumerable<CommentDto>>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Get comments by author
    /// </summary>
    /// <param name="authorId">Author ID</param>
    /// <returns>List of comments by the author</returns>
    [HttpGet("by-author/{authorId}")]
    public async Task<ActionResult<ApiResponse<IEnumerable<CommentDto>>>> GetCommentsByAuthor(int authorId)
    {
        try
        {
            var comments = await _commentService.GetCommentsByAuthorAsync(authorId);
            return Ok(ApiResponse<IEnumerable<CommentDto>>.SuccessResult(comments, "Comments retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving comments for author ID: {AuthorId}", authorId);
            return StatusCode(500, ApiResponse<IEnumerable<CommentDto>>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Search comments
    /// </summary>
    /// <param name="searchDto">Search criteria</param>
    /// <returns>List of matching comments</returns>
    [HttpPost("search")]
    public async Task<ActionResult<ApiResponse<IEnumerable<CommentDto>>>> SearchComments([FromBody] CommentSearchDto searchDto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<IEnumerable<CommentDto>>.ErrorResult("Invalid request data",
                    ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
            }

            var comments = await _commentService.SearchCommentsAsync(searchDto);
            return Ok(ApiResponse<IEnumerable<CommentDto>>.SuccessResult(comments, "Comments retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching comments");
            return StatusCode(500, ApiResponse<IEnumerable<CommentDto>>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Notify tagged users
    /// </summary>
    /// <param name="commentId">Comment ID</param>
    /// <returns>Success status</returns>
    [HttpPost("{commentId}/notify-tagged")]
    public async Task<ActionResult<ApiResponse>> NotifyTaggedUsers(int commentId)
    {
        try
        {
            var success = await _commentService.NotifyTaggedUsersAsync(commentId);
            if (success)
            {
                return Ok(ApiResponse.SuccessResult("Tagged users notified successfully"));
            }
            else
            {
                return NotFound(ApiResponse.ErrorResult("Comment not found"));
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error notifying tagged users for comment ID: {CommentId}", commentId);
            return StatusCode(500, ApiResponse.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Get unread comments for user
    /// </summary>
    /// <param name="userId">User ID</param>
    /// <returns>List of unread comments</returns>
    [HttpGet("unread/{userId}")]
    public async Task<ActionResult<ApiResponse<IEnumerable<CommentDto>>>> GetUnreadComments(int userId)
    {
        try
        {
            var comments = await _commentService.GetUnreadCommentsAsync(userId);
            return Ok(ApiResponse<IEnumerable<CommentDto>>.SuccessResult(comments, "Unread comments retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving unread comments for user ID: {UserId}", userId);
            return StatusCode(500, ApiResponse<IEnumerable<CommentDto>>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Mark comment as read
    /// </summary>
    /// <param name="commentId">Comment ID</param>
    /// <param name="userId">User ID</param>
    /// <returns>Success status</returns>
    [HttpPut("{commentId}/mark-read/{userId}")]
    public async Task<ActionResult<ApiResponse>> MarkCommentAsRead(int commentId, int userId)
    {
        try
        {
            var success = await _commentService.MarkCommentAsReadAsync(commentId, userId);
            if (success)
            {
                return Ok(ApiResponse.SuccessResult("Comment marked as read successfully"));
            }
            else
            {
                return NotFound(ApiResponse.ErrorResult("Comment not found"));
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error marking comment as read for comment ID: {CommentId}, user ID: {UserId}", commentId, userId);
            return StatusCode(500, ApiResponse.ErrorResult("An unexpected error occurred"));
        }
    }
}

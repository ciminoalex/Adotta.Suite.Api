using ADOTTA.Backend.Core.Interfaces;
using ADOTTA.Backend.Core.Models;
using ADOTTA.Backend.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ADOTTA.Backend.Infrastructure.Repositories;

public class CommentRepository : Repository<Comment>, ICommentRepository
{
    public CommentRepository(ADOTTADbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Comment>> GetByProjectAsync(int projectId)
    {
        return await _context.Comments
            .Where(c => c.EntityType == "project" && c.EntityId == projectId)
            .ToListAsync();
    }

    public async Task<IEnumerable<Comment>> GetByUserAsync(int userId)
    {
        return await _context.Comments
            .Where(c => c.AuthorId == userId)
            .ToListAsync();
    }

    public async Task<IEnumerable<Comment>> GetByEntityAsync(string entityType, int entityId)
    {
        return await _context.Comments
            .Where(c => c.EntityType == entityType && c.EntityId == entityId)
            .ToListAsync();
    }

    public async Task<IEnumerable<Comment>> GetRecentAsync(int count = 10)
    {
        return await _context.Comments
            .OrderByDescending(c => c.CreatedAt)
            .Take(count)
            .ToListAsync();
    }

    public async Task<IEnumerable<Comment>> SearchAsync(string searchTerm)
    {
        return await _context.Comments
            .Where(c => c.Content.Contains(searchTerm))
            .ToListAsync();
    }
}

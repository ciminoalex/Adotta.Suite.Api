using ADOTTA.Backend.Core.Models;

namespace ADOTTA.Backend.Core.Interfaces;

public interface ICommentRepository : IRepository<Comment>
{
    Task<IEnumerable<Comment>> GetByProjectAsync(int projectId);
    Task<IEnumerable<Comment>> GetByUserAsync(int userId);
    Task<IEnumerable<Comment>> GetByEntityAsync(string entityType, int entityId);
    Task<IEnumerable<Comment>> GetRecentAsync(int count = 10);
    Task<IEnumerable<Comment>> SearchAsync(string searchTerm);
}

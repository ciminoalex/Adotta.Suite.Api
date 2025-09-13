using ADOTTA.Backend.Core.Models;

namespace ADOTTA.Backend.Core.Interfaces;

public interface ITeamMemberRepository : IRepository<TeamMember>
{
    Task<IEnumerable<TeamMember>> GetByTeamAsync(int teamId);
    Task<IEnumerable<TeamMember>> GetByUserAsync(int userId);
    Task<TeamMember?> GetByTeamAndUserAsync(int teamId, int userId);
}

using ADOTTA.Backend.Core.Interfaces;
using ADOTTA.Backend.Core.Models;
using ADOTTA.Backend.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ADOTTA.Backend.Infrastructure.Repositories;

public class TeamMemberRepository : Repository<TeamMember>, ITeamMemberRepository
{
    public TeamMemberRepository(ADOTTADbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<TeamMember>> GetByTeamAsync(int teamId)
    {
        return await _context.TeamMembers
            .Where(tm => tm.TeamId == teamId)
            .ToListAsync();
    }

    public async Task<IEnumerable<TeamMember>> GetByUserAsync(int userId)
    {
        return await _context.TeamMembers
            .Where(tm => tm.UserId == userId)
            .ToListAsync();
    }

    public async Task<TeamMember?> GetByTeamAndUserAsync(int teamId, int userId)
    {
        return await _context.TeamMembers
            .FirstOrDefaultAsync(tm => tm.TeamId == teamId && tm.UserId == userId);
    }
}

using ADOTTA.Backend.Core.Interfaces;
using ADOTTA.Backend.Core.Models;
using ADOTTA.Backend.Infrastructure.Data;
using ADOTTA.Backend.Shared.Enums;
using Microsoft.EntityFrameworkCore;

namespace ADOTTA.Backend.Infrastructure.Repositories;

public class TeamRepository : Repository<Team>, ITeamRepository
{
    public TeamRepository(ADOTTADbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Team>> GetByTypeAsync(TeamType teamType)
    {
        return await _context.Teams
            .Where(t => t.TeamType == teamType)
            .ToListAsync();
    }

    public async Task<IEnumerable<Team>> SearchAsync(string searchTerm)
    {
        return await _context.Teams
            .Where(t => t.Name.Contains(searchTerm) || 
                       t.Description.Contains(searchTerm))
            .ToListAsync();
    }
}

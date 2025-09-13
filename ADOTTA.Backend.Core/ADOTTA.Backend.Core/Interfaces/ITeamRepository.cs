using ADOTTA.Backend.Core.Models;
using ADOTTA.Backend.Shared.Enums;

namespace ADOTTA.Backend.Core.Interfaces;

public interface ITeamRepository : IRepository<Team>
{
    Task<IEnumerable<Team>> GetByTypeAsync(TeamType teamType);
    Task<IEnumerable<Team>> SearchAsync(string searchTerm);
}

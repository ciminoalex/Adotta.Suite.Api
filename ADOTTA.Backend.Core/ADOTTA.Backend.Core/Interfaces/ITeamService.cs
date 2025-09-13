using ADOTTA.Backend.Shared.DTOs.Common;
using ADOTTA.Backend.Shared.DTOs.Teams;

namespace ADOTTA.Backend.Core.Interfaces;

public interface ITeamService
{
    Task<PagedResult<TeamDto>> GetTeamsAsync(PagedQuery query);
    Task<TeamDto?> GetTeamByIdAsync(int id);
    Task<TeamDto> CreateTeamAsync(CreateTeamDto dto);
    Task<TeamDto> UpdateTeamAsync(UpdateTeamDto dto);
    Task<bool> DeleteTeamAsync(int id);
    Task<IEnumerable<TeamMemberDto>> GetTeamMembersAsync(int teamId);
    Task<TeamMemberDto> AddTeamMemberAsync(AddTeamMemberDto dto);
    Task<bool> RemoveTeamMemberAsync(int teamId, int userId);
    Task<bool> UpdateTeamMemberAsync(UpdateTeamMemberDto dto);
    Task<IEnumerable<TeamDto>> SearchTeamsAsync(TeamSearchDto searchDto);
    Task<TeamDto?> GetTeamByCodeAsync(string code);
    Task<bool> ExistsTeamByCodeAsync(string code);
    Task<bool> ActivateTeamAsync(int id);
    Task<bool> DeactivateTeamAsync(int id);
}

using ADOTTA.Backend.Core.Interfaces;
using ADOTTA.Backend.Core.Models;
using ADOTTA.Backend.Shared.DTOs.Common;
using ADOTTA.Backend.Shared.DTOs.Teams;
using ADOTTA.Backend.Shared.Exceptions;
using ADOTTA.Backend.Shared.Enums;
using AutoMapper;

namespace ADOTTA.Backend.Core.Services;

public class TeamService : ITeamService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public TeamService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<PagedResult<TeamDto>> GetTeamsAsync(PagedQuery query)
    {
        var teams = await _unitOfWork.Teams.GetAllAsync();
        
        // Apply search filter
        if (!string.IsNullOrEmpty(query.SearchTerm))
        {
            teams = teams.Where(t => 
                t.Name.Contains(query.SearchTerm, StringComparison.OrdinalIgnoreCase) ||
                t.Description.Contains(query.SearchTerm, StringComparison.OrdinalIgnoreCase));
        }

        var totalCount = teams.Count();
        var pagedTeams = teams
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToList();

        var teamDtos = _mapper.Map<List<TeamDto>>(pagedTeams);
        return new PagedResult<TeamDto>(teamDtos, totalCount, query.PageNumber, query.PageSize);
    }

    public async Task<TeamDto?> GetTeamByIdAsync(int id)
    {
        var team = await _unitOfWork.Teams.GetByIdAsync(id);
        return team != null ? _mapper.Map<TeamDto>(team) : null;
    }

    public async Task<TeamDto> CreateTeamAsync(CreateTeamDto dto)
    {
        if (await ExistsTeamByCodeAsync(dto.Code))
        {
            throw new ConflictException($"Team with code '{dto.Code}' already exists");
        }

        var team = _mapper.Map<Team>(dto);
        team.CreatedAt = DateTime.UtcNow;
        team.IsActive = true;

        var createdTeam = await _unitOfWork.Teams.AddAsync(team);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<TeamDto>(createdTeam);
    }

    public async Task<TeamDto> UpdateTeamAsync(UpdateTeamDto dto)
    {
        var team = await _unitOfWork.Teams.GetByIdAsync(dto.Id);
        if (team == null)
        {
            throw new NotFoundException("Team", dto.Id);
        }

        // Check code uniqueness if code is being changed
        if (team.Code != dto.Code && await ExistsTeamByCodeAsync(dto.Code))
        {
            throw new ConflictException($"Team with code '{dto.Code}' already exists");
        }

        _mapper.Map(dto, team);
        await _unitOfWork.Teams.UpdateAsync(team);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<TeamDto>(team);
    }

    public async Task<bool> DeleteTeamAsync(int id)
    {
        var team = await _unitOfWork.Teams.GetByIdAsync(id);
        if (team == null)
        {
            return false;
        }

        await _unitOfWork.Teams.DeleteByIdAsync(id);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    public async Task<IEnumerable<TeamMemberDto>> GetTeamMembersAsync(int teamId)
    {
        var teamMembers = await _unitOfWork.TeamMembers.GetAllAsync();
        var members = teamMembers.Where(tm => tm.TeamId == teamId);
        return _mapper.Map<IEnumerable<TeamMemberDto>>(members);
    }

    public async Task<TeamMemberDto> AddTeamMemberAsync(AddTeamMemberDto dto)
    {
        if (await ExistsTeamMemberAsync(dto.TeamId, dto.UserId))
        {
            throw new ConflictException($"User is already a member of this team");
        }

        var teamMember = _mapper.Map<TeamMember>(dto);
        teamMember.JoinedAt = DateTime.UtcNow;

        var createdTeamMember = await _unitOfWork.TeamMembers.AddAsync(teamMember);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<TeamMemberDto>(createdTeamMember);
    }

    public async Task<bool> UpdateTeamMemberAsync(UpdateTeamMemberDto dto)
    {
        var teamMember = await _unitOfWork.TeamMembers.GetAllAsync();
        // This would need to be implemented based on actual DTO structure
        var member = teamMember.FirstOrDefault(tm => tm.TeamId == 0 && tm.UserId == 0); // Placeholder
        
        if (member == null)
        {
            return false;
        }

        _mapper.Map(dto, member);
        await _unitOfWork.TeamMembers.UpdateAsync(member);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    public async Task<bool> RemoveTeamMemberAsync(int teamId, int userId)
    {
        var teamMembers = await _unitOfWork.TeamMembers.GetAllAsync();
        var member = teamMembers.FirstOrDefault(tm => tm.TeamId == teamId && tm.UserId == userId);
        
        if (member == null)
        {
            return false;
        }

        await _unitOfWork.TeamMembers.DeleteAsync(member);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    public async Task<IEnumerable<TeamDto>> SearchTeamsAsync(TeamSearchDto searchDto)
    {
        var teams = await _unitOfWork.Teams.GetAllAsync();
        
        if (!string.IsNullOrEmpty(searchDto.SearchTerm))
        {
            teams = teams.Where(t => 
                t.Name.Contains(searchDto.SearchTerm, StringComparison.OrdinalIgnoreCase) ||
                t.Description.Contains(searchDto.SearchTerm, StringComparison.OrdinalIgnoreCase));
        }

        // TeamType filtering would need to be implemented based on actual DTO structure

        if (searchDto.IsActive.HasValue)
        {
            teams = teams.Where(t => t.IsActive == searchDto.IsActive.Value);
        }

        return _mapper.Map<IEnumerable<TeamDto>>(teams);
    }

    public async Task<TeamDto?> GetTeamByCodeAsync(string code)
    {
        var teams = await _unitOfWork.Teams.GetAllAsync();
        var team = teams.FirstOrDefault(t => t.Code == code);
        return team != null ? _mapper.Map<TeamDto>(team) : null;
    }

    public async Task<bool> ActivateTeamAsync(int id)
    {
        var team = await _unitOfWork.Teams.GetByIdAsync(id);
        if (team == null)
        {
            return false;
        }

        team.IsActive = true;
        await _unitOfWork.Teams.UpdateAsync(team);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeactivateTeamAsync(int id)
    {
        var team = await _unitOfWork.Teams.GetByIdAsync(id);
        if (team == null)
        {
            return false;
        }

        team.IsActive = false;
        await _unitOfWork.Teams.UpdateAsync(team);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    public async Task<bool> ExistsTeamByCodeAsync(string code)
    {
        var teams = await _unitOfWork.Teams.GetAllAsync();
        return teams.Any(t => t.Code == code);
    }

    private async Task<bool> ExistsTeamMemberAsync(int teamId, int userId)
    {
        var teamMembers = await _unitOfWork.TeamMembers.GetAllAsync();
        return teamMembers.Any(tm => tm.TeamId == teamId && tm.UserId == userId);
    }
}
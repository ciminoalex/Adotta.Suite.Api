using ADOTTA.Backend.Core.Interfaces;
using ADOTTA.Backend.Shared.DTOs.Common;
using ADOTTA.Backend.Shared.DTOs.Teams;
using ADOTTA.Backend.Shared.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ADOTTA.Backend.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TeamsController : ControllerBase
{
    private readonly ITeamService _teamService;
    private readonly ILogger<TeamsController> _logger;

    public TeamsController(ITeamService teamService, ILogger<TeamsController> logger)
    {
        _teamService = teamService;
        _logger = logger;
    }

    /// <summary>
    /// Get all teams with pagination and filtering
    /// </summary>
    /// <param name="query">Pagination and search parameters</param>
    /// <returns>Paginated list of teams</returns>
    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<TeamDto>>>> GetTeams([FromQuery] PagedQuery query)
    {
        try
        {
            var result = await _teamService.GetTeamsAsync(query);
            return Ok(ApiResponse<PagedResult<TeamDto>>.SuccessResult(result, "Teams retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving teams");
            return StatusCode(500, ApiResponse<PagedResult<TeamDto>>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Get team by ID
    /// </summary>
    /// <param name="id">Team ID</param>
    /// <returns>Team details</returns>
    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<TeamDto>>> GetTeam(int id)
    {
        try
        {
            var team = await _teamService.GetTeamByIdAsync(id);
            if (team == null)
            {
                return NotFound(ApiResponse<TeamDto>.ErrorResult("Team not found"));
            }

            return Ok(ApiResponse<TeamDto>.SuccessResult(team, "Team retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving team with ID: {TeamId}", id);
            return StatusCode(500, ApiResponse<TeamDto>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Create a new team
    /// </summary>
    /// <param name="dto">Team creation data</param>
    /// <returns>Created team</returns>
    [HttpPost]
    public async Task<ActionResult<ApiResponse<TeamDto>>> CreateTeam([FromBody] CreateTeamDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<TeamDto>.ErrorResult("Invalid request data",
                    ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
            }

            var team = await _teamService.CreateTeamAsync(dto);
            return CreatedAtAction(nameof(GetTeam), new { id = team.Id },
                ApiResponse<TeamDto>.SuccessResult(team, "Team created successfully"));
        }
        catch (ConflictException ex)
        {
            _logger.LogWarning("Team creation failed: {Reason}", ex.Message);
            return Conflict(ApiResponse<TeamDto>.ErrorResult(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating team");
            return StatusCode(500, ApiResponse<TeamDto>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Update an existing team
    /// </summary>
    /// <param name="id">Team ID</param>
    /// <param name="dto">Team update data</param>
    /// <returns>Updated team</returns>
    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<TeamDto>>> UpdateTeam(int id, [FromBody] UpdateTeamDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<TeamDto>.ErrorResult("Invalid request data",
                    ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
            }

            if (id != dto.Id)
            {
                return BadRequest(ApiResponse<TeamDto>.ErrorResult("ID mismatch"));
            }

            var team = await _teamService.UpdateTeamAsync(dto);
            return Ok(ApiResponse<TeamDto>.SuccessResult(team, "Team updated successfully"));
        }
        catch (NotFoundException ex)
        {
            _logger.LogWarning("Team update failed: {Reason}", ex.Message);
            return NotFound(ApiResponse<TeamDto>.ErrorResult(ex.Message));
        }
        catch (ConflictException ex)
        {
            _logger.LogWarning("Team update failed: {Reason}", ex.Message);
            return Conflict(ApiResponse<TeamDto>.ErrorResult(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating team with ID: {TeamId}", id);
            return StatusCode(500, ApiResponse<TeamDto>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Delete a team
    /// </summary>
    /// <param name="id">Team ID</param>
    /// <returns>Success status</returns>
    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse>> DeleteTeam(int id)
    {
        try
        {
            var success = await _teamService.DeleteTeamAsync(id);
            if (success)
            {
                return Ok(ApiResponse.SuccessResult("Team deleted successfully"));
            }
            else
            {
                return NotFound(ApiResponse.ErrorResult("Team not found"));
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting team with ID: {TeamId}", id);
            return StatusCode(500, ApiResponse.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Get team members
    /// </summary>
    /// <param name="teamId">Team ID</param>
    /// <returns>List of team members</returns>
    [HttpGet("{teamId}/members")]
    public async Task<ActionResult<ApiResponse<IEnumerable<TeamMemberDto>>>> GetTeamMembers(int teamId)
    {
        try
        {
            var members = await _teamService.GetTeamMembersAsync(teamId);
            return Ok(ApiResponse<IEnumerable<TeamMemberDto>>.SuccessResult(members, "Team members retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving team members for team ID: {TeamId}", teamId);
            return StatusCode(500, ApiResponse<IEnumerable<TeamMemberDto>>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Add team member
    /// </summary>
    /// <param name="dto">Team member data</param>
    /// <returns>Created team member</returns>
    [HttpPost("members")]
    public async Task<ActionResult<ApiResponse<TeamMemberDto>>> AddTeamMember([FromBody] AddTeamMemberDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<TeamMemberDto>.ErrorResult("Invalid request data",
                    ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
            }

            var member = await _teamService.AddTeamMemberAsync(dto);
            return CreatedAtAction(nameof(GetTeamMembers), new { teamId = dto.TeamId },
                ApiResponse<TeamMemberDto>.SuccessResult(member, "Team member added successfully"));
        }
        catch (ConflictException ex)
        {
            _logger.LogWarning("Team member addition failed: {Reason}", ex.Message);
            return Conflict(ApiResponse<TeamMemberDto>.ErrorResult(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding team member");
            return StatusCode(500, ApiResponse<TeamMemberDto>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Update team member
    /// </summary>
    /// <param name="dto">Team member update data</param>
    /// <returns>Success status</returns>
    [HttpPut("members")]
    public async Task<ActionResult<ApiResponse>> UpdateTeamMember([FromBody] UpdateTeamMemberDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse.ErrorResult("Invalid request data",
                    ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
            }

            var success = await _teamService.UpdateTeamMemberAsync(dto);
            if (success)
            {
                return Ok(ApiResponse.SuccessResult("Team member updated successfully"));
            }
            else
            {
                return NotFound(ApiResponse.ErrorResult("Team member not found"));
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating team member");
            return StatusCode(500, ApiResponse.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Remove team member
    /// </summary>
    /// <param name="teamId">Team ID</param>
    /// <param name="userId">User ID</param>
    /// <returns>Success status</returns>
    [HttpDelete("{teamId}/members/{userId}")]
    public async Task<ActionResult<ApiResponse>> RemoveTeamMember(int teamId, int userId)
    {
        try
        {
            var success = await _teamService.RemoveTeamMemberAsync(teamId, userId);
            if (success)
            {
                return Ok(ApiResponse.SuccessResult("Team member removed successfully"));
            }
            else
            {
                return NotFound(ApiResponse.ErrorResult("Team member not found"));
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing team member from team ID: {TeamId}, user ID: {UserId}", teamId, userId);
            return StatusCode(500, ApiResponse.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Search teams
    /// </summary>
    /// <param name="searchDto">Search criteria</param>
    /// <returns>List of matching teams</returns>
    [HttpPost("search")]
    public async Task<ActionResult<ApiResponse<IEnumerable<TeamDto>>>> SearchTeams([FromBody] TeamSearchDto searchDto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<IEnumerable<TeamDto>>.ErrorResult("Invalid request data",
                    ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
            }

            var teams = await _teamService.SearchTeamsAsync(searchDto);
            return Ok(ApiResponse<IEnumerable<TeamDto>>.SuccessResult(teams, "Teams retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching teams");
            return StatusCode(500, ApiResponse<IEnumerable<TeamDto>>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Get team by code
    /// </summary>
    /// <param name="code">Team code</param>
    /// <returns>Team details</returns>
    [HttpGet("by-code/{code}")]
    public async Task<ActionResult<ApiResponse<TeamDto>>> GetTeamByCode(string code)
    {
        try
        {
            var team = await _teamService.GetTeamByCodeAsync(code);
            if (team == null)
            {
                return NotFound(ApiResponse<TeamDto>.ErrorResult("Team not found"));
            }

            return Ok(ApiResponse<TeamDto>.SuccessResult(team, "Team retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving team with code: {Code}", code);
            return StatusCode(500, ApiResponse<TeamDto>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Activate team
    /// </summary>
    /// <param name="id">Team ID</param>
    /// <returns>Success status</returns>
    [HttpPut("{id}/activate")]
    public async Task<ActionResult<ApiResponse>> ActivateTeam(int id)
    {
        try
        {
            var success = await _teamService.ActivateTeamAsync(id);
            if (success)
            {
                return Ok(ApiResponse.SuccessResult("Team activated successfully"));
            }
            else
            {
                return NotFound(ApiResponse.ErrorResult("Team not found"));
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error activating team with ID: {TeamId}", id);
            return StatusCode(500, ApiResponse.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Deactivate team
    /// </summary>
    /// <param name="id">Team ID</param>
    /// <returns>Success status</returns>
    [HttpPut("{id}/deactivate")]
    public async Task<ActionResult<ApiResponse>> DeactivateTeam(int id)
    {
        try
        {
            var success = await _teamService.DeactivateTeamAsync(id);
            if (success)
            {
                return Ok(ApiResponse.SuccessResult("Team deactivated successfully"));
            }
            else
            {
                return NotFound(ApiResponse.ErrorResult("Team not found"));
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deactivating team with ID: {TeamId}", id);
            return StatusCode(500, ApiResponse.ErrorResult("An unexpected error occurred"));
        }
    }
}

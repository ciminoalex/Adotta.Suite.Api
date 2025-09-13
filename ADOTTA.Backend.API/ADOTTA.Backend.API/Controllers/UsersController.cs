using ADOTTA.Backend.Core.Interfaces;
using ADOTTA.Backend.Shared.DTOs.Common;
using ADOTTA.Backend.Shared.DTOs.Users;
using ADOTTA.Backend.Shared.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ADOTTA.Backend.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly ILogger<UsersController> _logger;

    public UsersController(IUserService userService, ILogger<UsersController> logger)
    {
        _userService = userService;
        _logger = logger;
    }

    /// <summary>
    /// Get all users with pagination and filtering
    /// </summary>
    /// <param name="query">Pagination and search parameters</param>
    /// <returns>Paginated list of users</returns>
    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<UserDto>>>> GetUsers([FromQuery] PagedQuery query)
    {
        try
        {
            var result = await _userService.GetUsersAsync(query);
            return Ok(ApiResponse<PagedResult<UserDto>>.SuccessResult(result, "Users retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving users");
            return StatusCode(500, ApiResponse<PagedResult<UserDto>>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Get user by ID
    /// </summary>
    /// <param name="id">User ID</param>
    /// <returns>User details</returns>
    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<UserDto>>> GetUser(int id)
    {
        try
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null)
            {
                return NotFound(ApiResponse<UserDto>.ErrorResult("User not found"));
            }

            return Ok(ApiResponse<UserDto>.SuccessResult(user, "User retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving user with ID: {UserId}", id);
            return StatusCode(500, ApiResponse<UserDto>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Create a new user
    /// </summary>
    /// <param name="dto">User creation data</param>
    /// <returns>Created user</returns>
    [HttpPost]
    public async Task<ActionResult<ApiResponse<UserDto>>> CreateUser([FromBody] CreateUserDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<UserDto>.ErrorResult("Invalid request data",
                    ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
            }

            var user = await _userService.CreateUserAsync(dto);
            return CreatedAtAction(nameof(GetUser), new { id = user.Id },
                ApiResponse<UserDto>.SuccessResult(user, "User created successfully"));
        }
        catch (ConflictException ex)
        {
            _logger.LogWarning("User creation failed: {Reason}", ex.Message);
            return Conflict(ApiResponse<UserDto>.ErrorResult(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating user");
            return StatusCode(500, ApiResponse<UserDto>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Update an existing user
    /// </summary>
    /// <param name="id">User ID</param>
    /// <param name="dto">User update data</param>
    /// <returns>Updated user</returns>
    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<UserDto>>> UpdateUser(int id, [FromBody] UpdateUserDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<UserDto>.ErrorResult("Invalid request data",
                    ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
            }

            if (id != dto.Id)
            {
                return BadRequest(ApiResponse<UserDto>.ErrorResult("ID mismatch"));
            }

            var user = await _userService.UpdateUserAsync(dto);
            return Ok(ApiResponse<UserDto>.SuccessResult(user, "User updated successfully"));
        }
        catch (NotFoundException ex)
        {
            _logger.LogWarning("User update failed: {Reason}", ex.Message);
            return NotFound(ApiResponse<UserDto>.ErrorResult(ex.Message));
        }
        catch (ConflictException ex)
        {
            _logger.LogWarning("User update failed: {Reason}", ex.Message);
            return Conflict(ApiResponse<UserDto>.ErrorResult(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating user with ID: {UserId}", id);
            return StatusCode(500, ApiResponse<UserDto>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Delete a user
    /// </summary>
    /// <param name="id">User ID</param>
    /// <returns>Success status</returns>
    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse>> DeleteUser(int id)
    {
        try
        {
            var success = await _userService.DeleteUserAsync(id);
            if (success)
            {
                return Ok(ApiResponse.SuccessResult("User deleted successfully"));
            }
            else
            {
                return NotFound(ApiResponse.ErrorResult("User not found"));
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting user with ID: {UserId}", id);
            return StatusCode(500, ApiResponse.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Get user profile
    /// </summary>
    /// <param name="id">User ID</param>
    /// <returns>User profile</returns>
    [HttpGet("{id}/profile")]
    public async Task<ActionResult<ApiResponse<UserProfileDto>>> GetUserProfile(int id)
    {
        try
        {
            var profile = await _userService.GetUserProfileAsync(id);
            return Ok(ApiResponse<UserProfileDto>.SuccessResult(profile, "User profile retrieved successfully"));
        }
        catch (NotFoundException ex)
        {
            _logger.LogWarning("User profile not found: {Reason}", ex.Message);
            return NotFound(ApiResponse<UserProfileDto>.ErrorResult(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving user profile for ID: {UserId}", id);
            return StatusCode(500, ApiResponse<UserProfileDto>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Update user profile
    /// </summary>
    /// <param name="dto">Profile update data</param>
    /// <returns>Success status</returns>
    [HttpPut("profile")]
    public async Task<ActionResult<ApiResponse>> UpdateUserProfile([FromBody] UserProfileDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse.ErrorResult("Invalid request data",
                    ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
            }

            var success = await _userService.UpdateUserProfileAsync(dto);
            if (success)
            {
                return Ok(ApiResponse.SuccessResult("User profile updated successfully"));
            }
            else
            {
                return NotFound(ApiResponse.ErrorResult("User not found"));
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating user profile");
            return StatusCode(500, ApiResponse.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Search users
    /// </summary>
    /// <param name="searchDto">Search criteria</param>
    /// <returns>List of matching users</returns>
    [HttpPost("search")]
    public async Task<ActionResult<ApiResponse<IEnumerable<UserDto>>>> SearchUsers([FromBody] UserSearchDto searchDto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<IEnumerable<UserDto>>.ErrorResult("Invalid request data",
                    ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
            }

            var users = await _userService.SearchUsersAsync(searchDto);
            return Ok(ApiResponse<IEnumerable<UserDto>>.SuccessResult(users, "Users retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching users");
            return StatusCode(500, ApiResponse<IEnumerable<UserDto>>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Get users by role
    /// </summary>
    /// <param name="role">User role</param>
    /// <returns>List of users with the specified role</returns>
    [HttpGet("by-role/{role}")]
    public async Task<ActionResult<ApiResponse<IEnumerable<UserDto>>>> GetUsersByRole(string role)
    {
        try
        {
            var users = await _userService.GetUsersByRoleAsync(role);
            return Ok(ApiResponse<IEnumerable<UserDto>>.SuccessResult(users, "Users retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving users with role: {Role}", role);
            return StatusCode(500, ApiResponse<IEnumerable<UserDto>>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Get users by team
    /// </summary>
    /// <param name="teamId">Team ID</param>
    /// <returns>List of users in the team</returns>
    [HttpGet("by-team/{teamId}")]
    public async Task<ActionResult<ApiResponse<IEnumerable<UserDto>>>> GetUsersByTeam(int teamId)
    {
        try
        {
            var users = await _userService.GetUsersByTeamAsync(teamId);
            return Ok(ApiResponse<IEnumerable<UserDto>>.SuccessResult(users, "Users retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving users for team ID: {TeamId}", teamId);
            return StatusCode(500, ApiResponse<IEnumerable<UserDto>>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Activate user
    /// </summary>
    /// <param name="id">User ID</param>
    /// <returns>Success status</returns>
    [HttpPut("{id}/activate")]
    public async Task<ActionResult<ApiResponse>> ActivateUser(int id)
    {
        try
        {
            var success = await _userService.ActivateUserAsync(id);
            if (success)
            {
                return Ok(ApiResponse.SuccessResult("User activated successfully"));
            }
            else
            {
                return NotFound(ApiResponse.ErrorResult("User not found"));
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error activating user with ID: {UserId}", id);
            return StatusCode(500, ApiResponse.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Deactivate user
    /// </summary>
    /// <param name="id">User ID</param>
    /// <returns>Success status</returns>
    [HttpPut("{id}/deactivate")]
    public async Task<ActionResult<ApiResponse>> DeactivateUser(int id)
    {
        try
        {
            var success = await _userService.DeactivateUserAsync(id);
            if (success)
            {
                return Ok(ApiResponse.SuccessResult("User deactivated successfully"));
            }
            else
            {
                return NotFound(ApiResponse.ErrorResult("User not found"));
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deactivating user with ID: {UserId}", id);
            return StatusCode(500, ApiResponse.ErrorResult("An unexpected error occurred"));
        }
    }
}

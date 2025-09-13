using ADOTTA.Backend.Core.Interfaces;
using ADOTTA.Backend.Shared.DTOs.Auth;
using ADOTTA.Backend.Shared.DTOs.Common;
using ADOTTA.Backend.Shared.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ADOTTA.Backend.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IAuthService authService, ILogger<AuthController> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    /// <summary>
    /// Authenticate user and return JWT token
    /// </summary>
    /// <param name="request">Login credentials</param>
    /// <returns>JWT token and user information</returns>
    [HttpPost("login")]
    public async Task<ActionResult<ApiResponse<LoginResponse>>> Login([FromBody] LoginRequest request)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<LoginResponse>.ErrorResult("Invalid request data", 
                    ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
            }

            var result = await _authService.LoginAsync(request);
            return Ok(ApiResponse<LoginResponse>.SuccessResult(result, "Login successful"));
        }
        catch (UnauthorizedException ex)
        {
            _logger.LogWarning("Login failed for email: {Email}, Reason: {Reason}", request.Email, ex.Message);
            return Unauthorized(ApiResponse<LoginResponse>.ErrorResult("Invalid credentials"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during login for email: {Email}", request.Email);
            return StatusCode(500, ApiResponse<LoginResponse>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Refresh JWT token using refresh token
    /// </summary>
    /// <param name="request">Refresh token request</param>
    /// <returns>New JWT token</returns>
    [HttpPost("refresh")]
    public async Task<ActionResult<ApiResponse<LoginResponse>>> RefreshToken([FromBody] RefreshTokenRequest request)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<LoginResponse>.ErrorResult("Invalid request data",
                    ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
            }

            var result = await _authService.RefreshTokenAsync(request);
            return Ok(ApiResponse<LoginResponse>.SuccessResult(result, "Token refreshed successfully"));
        }
        catch (UnauthorizedException ex)
        {
            _logger.LogWarning("Token refresh failed: {Reason}", ex.Message);
            return Unauthorized(ApiResponse<LoginResponse>.ErrorResult("Invalid refresh token"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during token refresh");
            return StatusCode(500, ApiResponse<LoginResponse>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Logout user and revoke refresh token
    /// </summary>
    /// <param name="request">Refresh token to revoke</param>
    /// <returns>Success status</returns>
    [HttpPost("logout")]
    [Authorize]
    public async Task<ActionResult<ApiResponse>> Logout([FromBody] RefreshTokenRequest request)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse.ErrorResult("Invalid request data",
                    ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
            }

            var success = await _authService.LogoutAsync(request.RefreshToken);
            if (success)
            {
                return Ok(ApiResponse.SuccessResult("Logout successful"));
            }
            else
            {
                return BadRequest(ApiResponse.ErrorResult("Logout failed"));
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during logout");
            return StatusCode(500, ApiResponse.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Get current user information
    /// </summary>
    /// <returns>Current user information</returns>
    [HttpGet("me")]
    [Authorize]
    public async Task<ActionResult<ApiResponse<UserInfo>>> GetCurrentUser()
    {
        try
        {
            var userIdClaim = User.FindFirst("sub")?.Value ?? User.FindFirst("nameid")?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized(ApiResponse<UserInfo>.ErrorResult("Invalid user token"));
            }

            var userInfo = await _authService.GetUserInfoAsync(userId);
            return Ok(ApiResponse<UserInfo>.SuccessResult(userInfo, "User information retrieved successfully"));
        }
        catch (NotFoundException ex)
        {
            _logger.LogWarning("User not found: {Message}", ex.Message);
            return NotFound(ApiResponse<UserInfo>.ErrorResult("User not found"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error while getting user information");
            return StatusCode(500, ApiResponse<UserInfo>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Change user password
    /// </summary>
    /// <param name="request">Password change request</param>
    /// <returns>Success status</returns>
    [HttpPut("change-password")]
    [Authorize]
    public async Task<ActionResult<ApiResponse>> ChangePassword([FromBody] ChangePasswordDto request)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse.ErrorResult("Invalid request data",
                    ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
            }

            var userIdClaim = User.FindFirst("sub")?.Value ?? User.FindFirst("nameid")?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized(ApiResponse.ErrorResult("Invalid user token"));
            }

            var success = await _authService.ChangePasswordAsync(userId, request.CurrentPassword, request.NewPassword);
            if (success)
            {
                return Ok(ApiResponse.SuccessResult("Password changed successfully"));
            }
            else
            {
                return BadRequest(ApiResponse.ErrorResult("Password change failed"));
            }
        }
        catch (UnauthorizedException ex)
        {
            _logger.LogWarning("Password change failed: {Reason}", ex.Message);
            return Unauthorized(ApiResponse.ErrorResult("Current password is incorrect"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during password change");
            return StatusCode(500, ApiResponse.ErrorResult("An unexpected error occurred"));
        }
    }
}

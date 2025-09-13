using ADOTTA.Backend.Shared.DTOs.Common;
using ADOTTA.Backend.Shared.DTOs.Users;
using ADOTTA.Backend.Shared.DTOs.Auth;

namespace ADOTTA.Backend.Core.Interfaces;

public interface IUserService
{
    Task<PagedResult<UserDto>> GetUsersAsync(PagedQuery query);
    Task<UserDto?> GetUserByIdAsync(int id);
    Task<UserDto> CreateUserAsync(CreateUserDto dto);
    Task<UserDto> UpdateUserAsync(UpdateUserDto dto);
    Task<bool> DeleteUserAsync(int id);
    Task<IEnumerable<UserDto>> SearchUsersAsync(UserSearchDto searchDto);
    Task<UserDto?> GetUserByEmailAsync(string email);
    Task<bool> ExistsUserByEmailAsync(string email);
    Task<UserProfileDto> GetUserProfileAsync(int id);
    Task<bool> UpdateUserProfileAsync(UserProfileDto dto);
    Task<bool> ChangePasswordAsync(int userId, ChangePasswordDto dto);
    Task<bool> ResetPasswordAsync(int userId, string newPassword);
    Task<IEnumerable<UserDto>> GetUsersByRoleAsync(string role);
    Task<IEnumerable<UserDto>> GetUsersByTeamAsync(int teamId);
    Task<bool> ActivateUserAsync(int id);
    Task<bool> DeactivateUserAsync(int id);
}

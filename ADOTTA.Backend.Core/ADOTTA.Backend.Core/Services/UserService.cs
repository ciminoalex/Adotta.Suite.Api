using ADOTTA.Backend.Core.Interfaces;
using ADOTTA.Backend.Core.Models;
using ADOTTA.Backend.Shared.DTOs.Common;
using ADOTTA.Backend.Shared.DTOs.Users;
using ADOTTA.Backend.Shared.DTOs.Auth;
using ADOTTA.Backend.Shared.Exceptions;
using ADOTTA.Backend.Shared.Utilities;
using ADOTTA.Backend.Shared.Enums;
using AutoMapper;

namespace ADOTTA.Backend.Core.Services;

public class UserService : IUserService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public UserService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<PagedResult<UserDto>> GetUsersAsync(PagedQuery query)
    {
        var users = await _unitOfWork.Users.GetAllAsync();
        
        // Apply search filter
        if (!string.IsNullOrEmpty(query.SearchTerm))
        {
            users = users.Where(u => 
                u.Name.Contains(query.SearchTerm, StringComparison.OrdinalIgnoreCase) ||
                u.Email.Contains(query.SearchTerm, StringComparison.OrdinalIgnoreCase));
        }

        var totalCount = users.Count();
        var pagedUsers = users
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToList();

        var userDtos = _mapper.Map<List<UserDto>>(pagedUsers);
        return new PagedResult<UserDto>(userDtos, totalCount, query.PageNumber, query.PageSize);
    }

    public async Task<UserDto?> GetUserByIdAsync(int id)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(id);
        return user != null ? _mapper.Map<UserDto>(user) : null;
    }

    public async Task<UserDto> CreateUserAsync(CreateUserDto dto)
    {
        if (await ExistsUserByEmailAsync(dto.Email))
        {
            throw new ConflictException($"User with email '{dto.Email}' already exists");
        }

        var user = _mapper.Map<User>(dto);
        user.PasswordHash = PasswordHasher.HashPassword(dto.Password);
        user.CreatedAt = DateTime.UtcNow;
        user.IsActive = dto.IsActive;

        var createdUser = await _unitOfWork.Users.AddAsync(user);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<UserDto>(createdUser);
    }

    public async Task<UserDto> UpdateUserAsync(UpdateUserDto dto)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(dto.Id);
        if (user == null)
        {
            throw new NotFoundException("User", dto.Id);
        }

        // Check email uniqueness if email is being changed
        if (user.Email != dto.Email && await ExistsUserByEmailAsync(dto.Email))
        {
            throw new ConflictException($"User with email '{dto.Email}' already exists");
        }

        _mapper.Map(dto, user);
        
        // Update password if provided
        if (!string.IsNullOrEmpty(dto.Password))
        {
            user.PasswordHash = PasswordHasher.HashPassword(dto.Password);
        }

        await _unitOfWork.Users.UpdateAsync(user);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<UserDto>(user);
    }

    public async Task<IEnumerable<UserDto>> SearchUsersAsync(UserSearchDto searchDto)
    {
        var users = await _unitOfWork.Users.GetAllAsync();
        
        if (!string.IsNullOrEmpty(searchDto.SearchTerm))
        {
            users = users.Where(u => 
                u.Name.Contains(searchDto.SearchTerm, StringComparison.OrdinalIgnoreCase) ||
                u.Email.Contains(searchDto.SearchTerm, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrEmpty(searchDto.Role))
        {
            if (Enum.TryParse<UserRole>(searchDto.Role, out var role))
            {
                users = users.Where(u => u.Role == role);
            }
        }

        if (!string.IsNullOrEmpty(searchDto.Department))
        {
            users = users.Where(u => u.Department == searchDto.Department);
        }

        if (searchDto.TeamId.HasValue)
        {
            users = users.Where(u => u.TeamId == searchDto.TeamId.Value);
        }

        if (searchDto.IsActive.HasValue)
        {
            users = users.Where(u => u.IsActive == searchDto.IsActive.Value);
        }

        return _mapper.Map<IEnumerable<UserDto>>(users);
    }

    public async Task<UserDto?> GetUserByEmailAsync(string email)
    {
        var user = await _unitOfWork.Users.GetByEmailAsync(email);
        return user != null ? _mapper.Map<UserDto>(user) : null;
    }

    public async Task<bool> ExistsUserByEmailAsync(string email)
    {
        var user = await _unitOfWork.Users.GetByEmailAsync(email);
        return user != null;
    }

    public async Task<UserProfileDto> GetUserProfileAsync(int id)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(id);
        if (user == null)
        {
            throw new NotFoundException("User", id);
        }

        return _mapper.Map<UserProfileDto>(user);
    }

    public async Task<bool> UpdateUserProfileAsync(UserProfileDto dto)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(dto.Id);
        if (user == null)
        {
            return false;
        }

        _mapper.Map(dto, user);
        await _unitOfWork.Users.UpdateAsync(user);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    public async Task<bool> ChangePasswordAsync(int userId, ChangePasswordDto dto)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(userId);
        if (user == null)
        {
            return false;
        }

        if (!PasswordHasher.VerifyPassword(dto.CurrentPassword, user.PasswordHash))
        {
            throw new UnauthorizedException("Current password is incorrect");
        }

        user.PasswordHash = PasswordHasher.HashPassword(dto.NewPassword);
        await _unitOfWork.Users.UpdateAsync(user);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    public async Task<bool> ResetPasswordAsync(int userId, string newPassword)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(userId);
        if (user == null)
        {
            return false;
        }

        user.PasswordHash = PasswordHasher.HashPassword(newPassword);
        await _unitOfWork.Users.UpdateAsync(user);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    public async Task<IEnumerable<UserDto>> GetUsersByRoleAsync(string role)
    {
        if (!Enum.TryParse<UserRole>(role, out var userRole))
        {
            return Enumerable.Empty<UserDto>();
        }

        var users = await _unitOfWork.Users.GetByRoleAsync(userRole);
        return _mapper.Map<IEnumerable<UserDto>>(users);
    }

    public async Task<IEnumerable<UserDto>> GetUsersByTeamAsync(int teamId)
    {
        var users = await _unitOfWork.Users.GetAllAsync();
        var teamUsers = users.Where(u => u.TeamId == teamId);
        return _mapper.Map<IEnumerable<UserDto>>(teamUsers);
    }

    public async Task<bool> ActivateUserAsync(int id)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(id);
        if (user == null)
        {
            return false;
        }

        user.IsActive = true;
        await _unitOfWork.Users.UpdateAsync(user);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeactivateUserAsync(int id)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(id);
        if (user == null)
        {
            return false;
        }

        user.IsActive = false;
        await _unitOfWork.Users.UpdateAsync(user);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteUserAsync(int id)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(id);
        if (user == null)
        {
            return false;
        }

        await _unitOfWork.Users.DeleteByIdAsync(id);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }
}
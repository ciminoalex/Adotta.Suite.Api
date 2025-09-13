using ADOTTA.Backend.Core.Interfaces;
using ADOTTA.Backend.Core.Models;
using ADOTTA.Backend.Shared.DTOs.Auth;
using ADOTTA.Backend.Shared.Exceptions;
using ADOTTA.Backend.Shared.Utilities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ADOTTA.Backend.Core.Services;

public class AuthService : IAuthService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IConfiguration _configuration;

    public AuthService(IUnitOfWork unitOfWork, IConfiguration configuration)
    {
        _unitOfWork = unitOfWork;
        _configuration = configuration;
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        var user = await _unitOfWork.Users.FirstOrDefaultAsync(u => u.Email == request.Email && u.IsActive);
        if (user == null || !PasswordHasher.VerifyPassword(request.Password, user.PasswordHash))
        {
            throw new UnauthorizedException("Invalid email or password");
        }

        // Update last login
        user.LastLoginAt = DateTime.UtcNow;
        await _unitOfWork.Users.UpdateAsync(user);

        // Generate tokens
        var accessToken = GenerateAccessToken(user);
        var refreshToken = GenerateRefreshToken();

        // Save refresh token
        var refreshTokenEntity = new RefreshToken
        {
            UserId = user.Id,
            Token = refreshToken,
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            CreatedAt = DateTime.UtcNow
        };
        await _unitOfWork.RefreshTokens.AddAsync(refreshTokenEntity);
        await _unitOfWork.SaveChangesAsync();

        return new LoginResponse
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            ExpiresAt = DateTime.UtcNow.AddMinutes(GetTokenExpirationMinutes()),
            User = new UserInfo
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role.ToString(),
                Avatar = user.Avatar ?? string.Empty,
                TeamId = user.TeamId,
                Department = user.Department,
                Position = user.Position
            }
        };
    }

    public async Task<LoginResponse> RefreshTokenAsync(RefreshTokenRequest request)
    {
        var refreshToken = await _unitOfWork.RefreshTokens.FirstOrDefaultAsync(rt => 
            rt.Token == request.RefreshToken && rt.IsActive);

        if (refreshToken == null)
        {
            throw new UnauthorizedException("Invalid refresh token");
        }

        var user = await _unitOfWork.Users.GetByIdAsync(refreshToken.UserId);
        if (user == null || !user.IsActive)
        {
            throw new UnauthorizedException("User not found or inactive");
        }

        // Revoke old refresh token
        refreshToken.RevokedAt = DateTime.UtcNow;
        refreshToken.ReasonRevoked = "Replaced by new token";
        await _unitOfWork.RefreshTokens.UpdateAsync(refreshToken);

        // Generate new tokens
        var newAccessToken = GenerateAccessToken(user);
        var newRefreshToken = GenerateRefreshToken();

        // Save new refresh token
        var newRefreshTokenEntity = new RefreshToken
        {
            UserId = user.Id,
            Token = newRefreshToken,
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            CreatedAt = DateTime.UtcNow,
            ReplacedByToken = newRefreshToken
        };
        await _unitOfWork.RefreshTokens.AddAsync(newRefreshTokenEntity);
        await _unitOfWork.SaveChangesAsync();

        return new LoginResponse
        {
            AccessToken = newAccessToken,
            RefreshToken = newRefreshToken,
            ExpiresAt = DateTime.UtcNow.AddMinutes(GetTokenExpirationMinutes()),
            User = new UserInfo
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role.ToString(),
                Avatar = user.Avatar ?? string.Empty,
                TeamId = user.TeamId,
                Department = user.Department,
                Position = user.Position
            }
        };
    }

    public async Task<bool> LogoutAsync(string refreshToken)
    {
        var token = await _unitOfWork.RefreshTokens.FirstOrDefaultAsync(rt => rt.Token == refreshToken);
        if (token == null)
        {
            return false;
        }

        token.RevokedAt = DateTime.UtcNow;
        token.ReasonRevoked = "User logout";
        await _unitOfWork.RefreshTokens.UpdateAsync(token);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    public async Task<bool> RevokeTokenAsync(string token)
    {
        var refreshToken = await _unitOfWork.RefreshTokens.FirstOrDefaultAsync(rt => rt.Token == token);
        if (refreshToken == null)
        {
            return false;
        }

        refreshToken.RevokedAt = DateTime.UtcNow;
        refreshToken.ReasonRevoked = "Token revoked";
        await _unitOfWork.RefreshTokens.UpdateAsync(refreshToken);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    public async Task<bool> RevokeAllUserTokensAsync(int userId)
    {
        var tokens = await _unitOfWork.RefreshTokens.FindAsync(rt => 
            rt.UserId == userId && rt.IsActive);

        foreach (var token in tokens)
        {
            token.RevokedAt = DateTime.UtcNow;
            token.ReasonRevoked = "All tokens revoked";
            await _unitOfWork.RefreshTokens.UpdateAsync(token);
        }

        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task<UserInfo> GetUserInfoAsync(int userId)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(userId);
        if (user == null)
        {
            throw new NotFoundException("User", userId);
        }

        return new UserInfo
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            Role = user.Role.ToString(),
            Avatar = user.Avatar ?? string.Empty,
            TeamId = user.TeamId,
            Department = user.Department,
            Position = user.Position
        };
    }

    public async Task<bool> ValidateTokenAsync(string token)
    {
        try
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(GetSecretKey());
            
            tokenHandler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = true,
                ValidIssuer = GetIssuer(),
                ValidateAudience = true,
                ValidAudience = GetAudience(),
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            }, out SecurityToken validatedToken);

            return true;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(userId);
        if (user == null)
        {
            return false;
        }

        if (!PasswordHasher.VerifyPassword(currentPassword, user.PasswordHash))
        {
            throw new UnauthorizedException("Current password is incorrect");
        }

        user.PasswordHash = PasswordHasher.HashPassword(newPassword);
        await _unitOfWork.Users.UpdateAsync(user);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    public async Task<string> GeneratePasswordResetTokenAsync(string email)
    {
        var user = await _unitOfWork.Users.FirstOrDefaultAsync(u => u.Email == email);
        if (user == null)
        {
            throw new NotFoundException("User", email);
        }

        // Generate a simple reset token (in production, use a more secure method)
        var token = Guid.NewGuid().ToString();
        // Store token in database with expiration
        // Implementation would depend on your requirements

        return token;
    }

    public async Task<bool> ResetPasswordAsync(string token, string newPassword)
    {
        // Validate token and reset password
        // Implementation would depend on your requirements
        return true;
    }

    public async Task<bool> VerifyEmailAsync(string token)
    {
        // Verify email token
        // Implementation would depend on your requirements
        return true;
    }

    public async Task<string> GenerateEmailVerificationTokenAsync(int userId)
    {
        // Generate email verification token
        // Implementation would depend on your requirements
        return Guid.NewGuid().ToString();
    }

    private string GenerateAccessToken(User user)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(GetSecretKey());
        
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role.ToString())
            }),
            Expires = DateTime.UtcNow.AddMinutes(GetTokenExpirationMinutes()),
            Issuer = GetIssuer(),
            Audience = GetAudience(),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }

    private string GenerateRefreshToken()
    {
        return Guid.NewGuid().ToString();
    }

    private string GetSecretKey()
    {
        return _configuration["JWT:SecretKey"] ?? "your-secret-key-here";
    }

    private string GetIssuer()
    {
        return _configuration["JWT:Issuer"] ?? "ADOTTA.API";
    }

    private string GetAudience()
    {
        return _configuration["JWT:Audience"] ?? "ADOTTA.Client";
    }

    private int GetTokenExpirationMinutes()
    {
        return int.Parse(_configuration["JWT:ExpirationMinutes"] ?? "60");
    }
}

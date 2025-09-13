using ADOTTA.Backend.Core.Interfaces;
using ADOTTA.Backend.Core.Models;
using ADOTTA.Backend.Infrastructure.Data;
using ADOTTA.Backend.Shared.Enums;
using Microsoft.EntityFrameworkCore;

namespace ADOTTA.Backend.Infrastructure.Repositories;

public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(ADOTTADbContext context) : base(context)
    {
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _context.Users
            .FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<IEnumerable<User>> GetByRoleAsync(UserRole role)
    {
        return await _context.Users
            .Where(u => u.Role == role)
            .ToListAsync();
    }

    public async Task<IEnumerable<User>> SearchAsync(string searchTerm)
    {
        return await _context.Users
            .Where(u => u.Name.Contains(searchTerm) || 
                       u.Email.Contains(searchTerm))
            .ToListAsync();
    }
}

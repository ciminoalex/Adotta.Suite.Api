using ADOTTA.Backend.Core.Models;
using ADOTTA.Backend.Shared.Enums;

namespace ADOTTA.Backend.Core.Interfaces;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByEmailAsync(string email);
    Task<IEnumerable<User>> GetByRoleAsync(UserRole role);
    Task<IEnumerable<User>> SearchAsync(string searchTerm);
}

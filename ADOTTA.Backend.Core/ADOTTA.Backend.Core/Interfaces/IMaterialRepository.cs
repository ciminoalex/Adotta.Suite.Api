using ADOTTA.Backend.Core.Models;
using ADOTTA.Backend.Shared.Enums;

namespace ADOTTA.Backend.Core.Interfaces;

public interface IMaterialRepository : IRepository<Material>
{
    Task<Material?> GetByCodeAsync(string code);
    Task<IEnumerable<Material>> GetByCategoryAsync(MaterialCategory category);
    Task<IEnumerable<Material>> GetLowStockAsync();
    Task<IEnumerable<Material>> SearchAsync(string searchTerm);
}

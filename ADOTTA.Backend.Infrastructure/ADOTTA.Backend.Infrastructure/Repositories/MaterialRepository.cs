using ADOTTA.Backend.Core.Interfaces;
using ADOTTA.Backend.Core.Models;
using ADOTTA.Backend.Infrastructure.Data;
using ADOTTA.Backend.Shared.Enums;
using Microsoft.EntityFrameworkCore;

namespace ADOTTA.Backend.Infrastructure.Repositories;

public class MaterialRepository : Repository<Material>, IMaterialRepository
{
    public MaterialRepository(ADOTTADbContext context) : base(context)
    {
    }

    public async Task<Material?> GetByCodeAsync(string code)
    {
        return await _context.Materials
            .FirstOrDefaultAsync(m => m.Code == code);
    }

    public async Task<IEnumerable<Material>> GetByCategoryAsync(MaterialCategory category)
    {
        return await _context.Materials
            .Where(m => m.Category == category)
            .ToListAsync();
    }

    public async Task<IEnumerable<Material>> GetLowStockAsync()
    {
        return await _context.Materials
            .Where(m => m.StockQuantity <= m.MinStockLevel)
            .ToListAsync();
    }

    public async Task<IEnumerable<Material>> SearchAsync(string searchTerm)
    {
        return await _context.Materials
            .Where(m => m.Name.Contains(searchTerm) || 
                       m.Code.Contains(searchTerm) || 
                       m.Description.Contains(searchTerm))
            .ToListAsync();
    }
}

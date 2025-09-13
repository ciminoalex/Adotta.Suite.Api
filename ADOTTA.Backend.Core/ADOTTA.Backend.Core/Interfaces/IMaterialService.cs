using ADOTTA.Backend.Shared.DTOs.Common;
using ADOTTA.Backend.Shared.DTOs.Materials;

namespace ADOTTA.Backend.Core.Interfaces;

public interface IMaterialService
{
    Task<PagedResult<MaterialDto>> GetMaterialsAsync(PagedQuery query);
    Task<MaterialDto?> GetMaterialByIdAsync(int id);
    Task<MaterialDto> CreateMaterialAsync(CreateMaterialDto dto);
    Task<MaterialDto> UpdateMaterialAsync(UpdateMaterialDto dto);
    Task<bool> DeleteMaterialAsync(int id);
    Task<IEnumerable<MaterialDto>> GetMaterialsByCategoryAsync(string category);
    Task<IEnumerable<LowStockMaterialDto>> GetLowStockMaterialsAsync();
    Task<bool> UpdateStockAsync(UpdateStockDto dto);
    Task<MaterialDto?> GetMaterialByCodeAsync(string code);
    Task<bool> ExistsMaterialByCodeAsync(string code);
    Task<IEnumerable<MaterialDto>> SearchMaterialsAsync(MaterialSearchDto searchDto);
    Task<IEnumerable<MaterialDto>> GetMaterialsBySupplierAsync(string supplier);
    Task<bool> ActivateMaterialAsync(int id);
    Task<bool> DeactivateMaterialAsync(int id);
}

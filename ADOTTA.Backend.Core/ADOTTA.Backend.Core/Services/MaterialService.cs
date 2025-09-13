using ADOTTA.Backend.Core.Interfaces;
using ADOTTA.Backend.Core.Models;
using ADOTTA.Backend.Shared.DTOs.Common;
using ADOTTA.Backend.Shared.DTOs.Materials;
using ADOTTA.Backend.Shared.Exceptions;
using ADOTTA.Backend.Shared.Enums;
using AutoMapper;

namespace ADOTTA.Backend.Core.Services;

public class MaterialService : IMaterialService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public MaterialService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<PagedResult<MaterialDto>> GetMaterialsAsync(PagedQuery query)
    {
        var materials = await _unitOfWork.Materials.GetAllAsync();
        
        // Apply search filter
        if (!string.IsNullOrEmpty(query.SearchTerm))
        {
            materials = materials.Where(m => 
                m.Name.Contains(query.SearchTerm, StringComparison.OrdinalIgnoreCase) ||
                m.Code.Contains(query.SearchTerm, StringComparison.OrdinalIgnoreCase) ||
                (m.Description != null && m.Description.Contains(query.SearchTerm, StringComparison.OrdinalIgnoreCase)));
        }

        var totalCount = materials.Count();
        var pagedMaterials = materials
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToList();

        var materialDtos = _mapper.Map<List<MaterialDto>>(pagedMaterials);
        return new PagedResult<MaterialDto>(materialDtos, totalCount, query.PageNumber, query.PageSize);
    }

    public async Task<MaterialDto?> GetMaterialByIdAsync(int id)
    {
        var material = await _unitOfWork.Materials.GetByIdAsync(id);
        return material != null ? _mapper.Map<MaterialDto>(material) : null;
    }

    public async Task<MaterialDto> CreateMaterialAsync(CreateMaterialDto dto)
    {
        if (await ExistsMaterialByCodeAsync(dto.Code))
        {
            throw new ConflictException($"Material with code '{dto.Code}' already exists");
        }

        var material = _mapper.Map<Material>(dto);
        material.CreatedAt = DateTime.UtcNow;
        material.IsActive = true;

        var createdMaterial = await _unitOfWork.Materials.AddAsync(material);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<MaterialDto>(createdMaterial);
    }

    public async Task<MaterialDto> UpdateMaterialAsync(UpdateMaterialDto dto)
    {
        var material = await _unitOfWork.Materials.GetByIdAsync(dto.Id);
        if (material == null)
        {
            throw new NotFoundException("Material", dto.Id);
        }

        // Check code uniqueness if code is being changed
        if (material.Code != dto.Code && await ExistsMaterialByCodeAsync(dto.Code))
        {
            throw new ConflictException($"Material with code '{dto.Code}' already exists");
        }

        _mapper.Map(dto, material);
        await _unitOfWork.Materials.UpdateAsync(material);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<MaterialDto>(material);
    }

    public async Task<bool> DeleteMaterialAsync(int id)
    {
        var material = await _unitOfWork.Materials.GetByIdAsync(id);
        if (material == null)
        {
            return false;
        }

        await _unitOfWork.Materials.DeleteByIdAsync(id);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    public async Task<IEnumerable<MaterialDto>> GetMaterialsByCategoryAsync(string category)
    {
        var materials = await _unitOfWork.Materials.GetAllAsync();
        var categoryMaterials = materials.Where(m => m.Category.ToString() == category);
        return _mapper.Map<IEnumerable<MaterialDto>>(categoryMaterials);
    }

    public async Task<IEnumerable<LowStockMaterialDto>> GetLowStockMaterialsAsync()
    {
        var materials = await _unitOfWork.Materials.GetAllAsync();
        var lowStockMaterials = materials
            .Where(m => m.StockQuantity <= m.MinStockLevel)
            .Select(m => new LowStockMaterialDto
            {
                Id = m.Id,
                Name = m.Name,
                Code = m.Code,
                // CurrentStock = m.StockQuantity, // Property doesn't exist in DTO
                // MinStockLevel = m.MinStockLevel, // Property doesn't exist in DTO
                // UnitOfMeasure = m.UnitOfMeasure // Property doesn't exist in model
            });

        return lowStockMaterials;
    }

    public async Task<bool> UpdateStockAsync(UpdateStockDto dto)
    {
        var material = await _unitOfWork.Materials.GetByIdAsync(dto.Id);
        if (material == null)
        {
            return false;
        }

        material.StockQuantity = dto.StockQuantity;
        await _unitOfWork.Materials.UpdateAsync(material);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    public async Task<MaterialDto?> GetMaterialByCodeAsync(string code)
    {
        var materials = await _unitOfWork.Materials.GetAllAsync();
        var material = materials.FirstOrDefault(m => m.Code == code);
        return material != null ? _mapper.Map<MaterialDto>(material) : null;
    }

    public async Task<IEnumerable<MaterialDto>> SearchMaterialsAsync(MaterialSearchDto searchDto)
    {
        var materials = await _unitOfWork.Materials.GetAllAsync();
        
        if (!string.IsNullOrEmpty(searchDto.SearchTerm))
        {
            materials = materials.Where(m => 
                m.Name.Contains(searchDto.SearchTerm, StringComparison.OrdinalIgnoreCase) ||
                m.Code.Contains(searchDto.SearchTerm, StringComparison.OrdinalIgnoreCase) ||
                (m.Description != null && m.Description.Contains(searchDto.SearchTerm, StringComparison.OrdinalIgnoreCase)));
        }

        if (!string.IsNullOrEmpty(searchDto.Category))
        {
            if (Enum.TryParse<MaterialCategory>(searchDto.Category, out var category))
            {
                materials = materials.Where(m => m.Category == category);
            }
        }

        // SupplierCode filtering would need to be implemented based on actual DTO structure

        if (searchDto.IsActive.HasValue)
        {
            materials = materials.Where(m => m.IsActive == searchDto.IsActive.Value);
        }

        return _mapper.Map<IEnumerable<MaterialDto>>(materials);
    }

    public async Task<IEnumerable<MaterialDto>> GetMaterialsBySupplierAsync(string supplierCode)
    {
        var materials = await _unitOfWork.Materials.GetAllAsync();
        var supplierMaterials = materials.Where(m => m.SupplierCode == supplierCode);
        return _mapper.Map<IEnumerable<MaterialDto>>(supplierMaterials);
    }

    public async Task<bool> ActivateMaterialAsync(int id)
    {
        var material = await _unitOfWork.Materials.GetByIdAsync(id);
        if (material == null)
        {
            return false;
        }

        material.IsActive = true;
        await _unitOfWork.Materials.UpdateAsync(material);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeactivateMaterialAsync(int id)
    {
        var material = await _unitOfWork.Materials.GetByIdAsync(id);
        if (material == null)
        {
            return false;
        }

        material.IsActive = false;
        await _unitOfWork.Materials.UpdateAsync(material);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    public async Task<bool> ExistsMaterialByCodeAsync(string code)
    {
        var materials = await _unitOfWork.Materials.GetAllAsync();
        return materials.Any(m => m.Code == code);
    }
}
using ADOTTA.Backend.Core.Interfaces;
using ADOTTA.Backend.Shared.DTOs.Common;
using ADOTTA.Backend.Shared.DTOs.Materials;
using ADOTTA.Backend.Shared.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ADOTTA.Backend.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MaterialsController : ControllerBase
{
    private readonly IMaterialService _materialService;
    private readonly ILogger<MaterialsController> _logger;

    public MaterialsController(IMaterialService materialService, ILogger<MaterialsController> logger)
    {
        _materialService = materialService;
        _logger = logger;
    }

    /// <summary>
    /// Get all materials with pagination and filtering
    /// </summary>
    /// <param name="query">Pagination and search parameters</param>
    /// <returns>Paginated list of materials</returns>
    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<MaterialDto>>>> GetMaterials([FromQuery] PagedQuery query)
    {
        try
        {
            var result = await _materialService.GetMaterialsAsync(query);
            return Ok(ApiResponse<PagedResult<MaterialDto>>.SuccessResult(result, "Materials retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving materials");
            return StatusCode(500, ApiResponse<PagedResult<MaterialDto>>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Get material by ID
    /// </summary>
    /// <param name="id">Material ID</param>
    /// <returns>Material details</returns>
    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<MaterialDto>>> GetMaterial(int id)
    {
        try
        {
            var material = await _materialService.GetMaterialByIdAsync(id);
            if (material == null)
            {
                return NotFound(ApiResponse<MaterialDto>.ErrorResult("Material not found"));
            }

            return Ok(ApiResponse<MaterialDto>.SuccessResult(material, "Material retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving material with ID: {MaterialId}", id);
            return StatusCode(500, ApiResponse<MaterialDto>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Create a new material
    /// </summary>
    /// <param name="dto">Material creation data</param>
    /// <returns>Created material</returns>
    [HttpPost]
    public async Task<ActionResult<ApiResponse<MaterialDto>>> CreateMaterial([FromBody] CreateMaterialDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<MaterialDto>.ErrorResult("Invalid request data",
                    ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
            }

            var material = await _materialService.CreateMaterialAsync(dto);
            return CreatedAtAction(nameof(GetMaterial), new { id = material.Id },
                ApiResponse<MaterialDto>.SuccessResult(material, "Material created successfully"));
        }
        catch (ConflictException ex)
        {
            _logger.LogWarning("Material creation failed: {Reason}", ex.Message);
            return Conflict(ApiResponse<MaterialDto>.ErrorResult(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating material");
            return StatusCode(500, ApiResponse<MaterialDto>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Update an existing material
    /// </summary>
    /// <param name="id">Material ID</param>
    /// <param name="dto">Material update data</param>
    /// <returns>Updated material</returns>
    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<MaterialDto>>> UpdateMaterial(int id, [FromBody] UpdateMaterialDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<MaterialDto>.ErrorResult("Invalid request data",
                    ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
            }

            if (id != dto.Id)
            {
                return BadRequest(ApiResponse<MaterialDto>.ErrorResult("ID mismatch"));
            }

            var material = await _materialService.UpdateMaterialAsync(dto);
            return Ok(ApiResponse<MaterialDto>.SuccessResult(material, "Material updated successfully"));
        }
        catch (NotFoundException ex)
        {
            _logger.LogWarning("Material update failed: {Reason}", ex.Message);
            return NotFound(ApiResponse<MaterialDto>.ErrorResult(ex.Message));
        }
        catch (ConflictException ex)
        {
            _logger.LogWarning("Material update failed: {Reason}", ex.Message);
            return Conflict(ApiResponse<MaterialDto>.ErrorResult(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating material with ID: {MaterialId}", id);
            return StatusCode(500, ApiResponse<MaterialDto>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Delete a material
    /// </summary>
    /// <param name="id">Material ID</param>
    /// <returns>Success status</returns>
    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse>> DeleteMaterial(int id)
    {
        try
        {
            var success = await _materialService.DeleteMaterialAsync(id);
            if (success)
            {
                return Ok(ApiResponse.SuccessResult("Material deleted successfully"));
            }
            else
            {
                return NotFound(ApiResponse.ErrorResult("Material not found"));
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting material with ID: {MaterialId}", id);
            return StatusCode(500, ApiResponse.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Get materials by category
    /// </summary>
    /// <param name="category">Material category</param>
    /// <returns>List of materials in the category</returns>
    [HttpGet("by-category/{category}")]
    public async Task<ActionResult<ApiResponse<IEnumerable<MaterialDto>>>> GetMaterialsByCategory(string category)
    {
        try
        {
            var materials = await _materialService.GetMaterialsByCategoryAsync(category);
            return Ok(ApiResponse<IEnumerable<MaterialDto>>.SuccessResult(materials, "Materials retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving materials for category: {Category}", category);
            return StatusCode(500, ApiResponse<IEnumerable<MaterialDto>>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Get low stock materials
    /// </summary>
    /// <returns>List of materials with low stock</returns>
    [HttpGet("low-stock")]
    public async Task<ActionResult<ApiResponse<IEnumerable<LowStockMaterialDto>>>> GetLowStockMaterials()
    {
        try
        {
            var materials = await _materialService.GetLowStockMaterialsAsync();
            return Ok(ApiResponse<IEnumerable<LowStockMaterialDto>>.SuccessResult(materials, "Low stock materials retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving low stock materials");
            return StatusCode(500, ApiResponse<IEnumerable<LowStockMaterialDto>>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Update material stock
    /// </summary>
    /// <param name="dto">Stock update data</param>
    /// <returns>Success status</returns>
    [HttpPut("update-stock")]
    public async Task<ActionResult<ApiResponse>> UpdateStock([FromBody] UpdateStockDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse.ErrorResult("Invalid request data",
                    ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
            }

            var success = await _materialService.UpdateStockAsync(dto);
            if (success)
            {
                return Ok(ApiResponse.SuccessResult("Stock updated successfully"));
            }
            else
            {
                return NotFound(ApiResponse.ErrorResult("Material not found"));
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating stock for material ID: {MaterialId}", dto.Id);
            return StatusCode(500, ApiResponse.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Get material by code
    /// </summary>
    /// <param name="code">Material code</param>
    /// <returns>Material details</returns>
    [HttpGet("by-code/{code}")]
    public async Task<ActionResult<ApiResponse<MaterialDto>>> GetMaterialByCode(string code)
    {
        try
        {
            var material = await _materialService.GetMaterialByCodeAsync(code);
            if (material == null)
            {
                return NotFound(ApiResponse<MaterialDto>.ErrorResult("Material not found"));
            }

            return Ok(ApiResponse<MaterialDto>.SuccessResult(material, "Material retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving material with code: {Code}", code);
            return StatusCode(500, ApiResponse<MaterialDto>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Search materials
    /// </summary>
    /// <param name="searchDto">Search criteria</param>
    /// <returns>List of matching materials</returns>
    [HttpPost("search")]
    public async Task<ActionResult<ApiResponse<IEnumerable<MaterialDto>>>> SearchMaterials([FromBody] MaterialSearchDto searchDto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<IEnumerable<MaterialDto>>.ErrorResult("Invalid request data",
                    ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
            }

            var materials = await _materialService.SearchMaterialsAsync(searchDto);
            return Ok(ApiResponse<IEnumerable<MaterialDto>>.SuccessResult(materials, "Materials retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching materials");
            return StatusCode(500, ApiResponse<IEnumerable<MaterialDto>>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Get materials by supplier
    /// </summary>
    /// <param name="supplierCode">Supplier code</param>
    /// <returns>List of materials from the supplier</returns>
    [HttpGet("by-supplier/{supplierCode}")]
    public async Task<ActionResult<ApiResponse<IEnumerable<MaterialDto>>>> GetMaterialsBySupplier(string supplierCode)
    {
        try
        {
            var materials = await _materialService.GetMaterialsBySupplierAsync(supplierCode);
            return Ok(ApiResponse<IEnumerable<MaterialDto>>.SuccessResult(materials, "Materials retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving materials for supplier: {SupplierCode}", supplierCode);
            return StatusCode(500, ApiResponse<IEnumerable<MaterialDto>>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Activate material
    /// </summary>
    /// <param name="id">Material ID</param>
    /// <returns>Success status</returns>
    [HttpPut("{id}/activate")]
    public async Task<ActionResult<ApiResponse>> ActivateMaterial(int id)
    {
        try
        {
            var success = await _materialService.ActivateMaterialAsync(id);
            if (success)
            {
                return Ok(ApiResponse.SuccessResult("Material activated successfully"));
            }
            else
            {
                return NotFound(ApiResponse.ErrorResult("Material not found"));
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error activating material with ID: {MaterialId}", id);
            return StatusCode(500, ApiResponse.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Deactivate material
    /// </summary>
    /// <param name="id">Material ID</param>
    /// <returns>Success status</returns>
    [HttpPut("{id}/deactivate")]
    public async Task<ActionResult<ApiResponse>> DeactivateMaterial(int id)
    {
        try
        {
            var success = await _materialService.DeactivateMaterialAsync(id);
            if (success)
            {
                return Ok(ApiResponse.SuccessResult("Material deactivated successfully"));
            }
            else
            {
                return NotFound(ApiResponse.ErrorResult("Material not found"));
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deactivating material with ID: {MaterialId}", id);
            return StatusCode(500, ApiResponse.ErrorResult("An unexpected error occurred"));
        }
    }
}

using ADOTTA.Backend.Core.Interfaces;
using ADOTTA.Backend.Shared.DTOs.Common;
using ADOTTA.Backend.Shared.DTOs.Lookups;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ADOTTA.Backend.API.Controllers;

[ApiController]
[Route("api/lookup")]
[Authorize]
public class LookupController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<LookupController> _logger;

    public LookupController(IUnitOfWork unitOfWork, ILogger<LookupController> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    /// <summary>
    /// Get all project states
    /// </summary>
    /// <returns>List of project states</returns>
    [HttpGet("project-states")]
    public async Task<ActionResult<ApiResponse<IEnumerable<ProjectStateDto>>>> GetProjectStates()
    {
        try
        {
            var states = await _unitOfWork.ProjectStates.FindAsync(s => s.IsActive);
            var result = states.Select(s => new ProjectStateDto
            {
                Id = s.Id,
                Name = s.Name,
                Code = s.Code,
                IsActive = s.IsActive,
                CreatedAt = s.CreatedAt,
                UpdatedAt = s.UpdatedAt
            });

            return Ok(ApiResponse<IEnumerable<ProjectStateDto>>.SuccessResult(result, "Project states retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving project states");
            return StatusCode(500, ApiResponse<IEnumerable<ProjectStateDto>>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Get all project cities
    /// </summary>
    /// <returns>List of project cities</returns>
    [HttpGet("project-cities")]
    public async Task<ActionResult<ApiResponse<IEnumerable<ProjectCityDto>>>> GetProjectCities()
    {
        try
        {
            var cities = await _unitOfWork.ProjectCities.FindAsync(c => c.IsActive);
            var result = cities.Select(c => new ProjectCityDto
            {
                Id = c.Id,
                Name = c.Name,
                StateId = c.StateId,
                StateName = c.State?.Name,
                IsActive = c.IsActive,
                CreatedAt = c.CreatedAt,
                UpdatedAt = c.UpdatedAt
            });

            return Ok(ApiResponse<IEnumerable<ProjectCityDto>>.SuccessResult(result, "Project cities retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving project cities");
            return StatusCode(500, ApiResponse<IEnumerable<ProjectCityDto>>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Get all technical teams
    /// </summary>
    /// <returns>List of technical teams</returns>
    [HttpGet("technical-teams")]
    public async Task<ActionResult<ApiResponse<IEnumerable<TechnicalTeamDto>>>> GetTechnicalTeams()
    {
        try
        {
            var teams = await _unitOfWork.TechnicalTeams.FindAsync(t => t.IsActive);
            var result = teams.Select(t => new TechnicalTeamDto
            {
                Id = t.Id,
                Name = t.Name,
                Specialization = t.Specialization,
                IsActive = t.IsActive,
                CreatedAt = t.CreatedAt,
                UpdatedAt = t.UpdatedAt
            });

            return Ok(ApiResponse<IEnumerable<TechnicalTeamDto>>.SuccessResult(result, "Technical teams retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving technical teams");
            return StatusCode(500, ApiResponse<IEnumerable<TechnicalTeamDto>>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Get all APL teams
    /// </summary>
    /// <returns>List of APL teams</returns>
    [HttpGet("apl-teams")]
    public async Task<ActionResult<ApiResponse<IEnumerable<AplTeamDto>>>> GetAplTeams()
    {
        try
        {
            var teams = await _unitOfWork.AplTeams.FindAsync(t => t.IsActive);
            var result = teams.Select(t => new AplTeamDto
            {
                Id = t.Id,
                Name = t.Name,
                Email = t.Email,
                IsActive = t.IsActive,
                CreatedAt = t.CreatedAt,
                UpdatedAt = t.UpdatedAt
            });

            return Ok(ApiResponse<IEnumerable<AplTeamDto>>.SuccessResult(result, "APL teams retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving APL teams");
            return StatusCode(500, ApiResponse<IEnumerable<AplTeamDto>>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Get all sales representatives
    /// </summary>
    /// <returns>List of sales representatives</returns>
    [HttpGet("sales")]
    public async Task<ActionResult<ApiResponse<IEnumerable<SalesDto>>>> GetSales()
    {
        try
        {
            var sales = await _unitOfWork.Sales.FindAsync(s => s.IsActive);
            var result = sales.Select(s => new SalesDto
            {
                Id = s.Id,
                Name = s.Name,
                Zone = s.Zone,
                IsActive = s.IsActive,
                CreatedAt = s.CreatedAt,
                UpdatedAt = s.UpdatedAt
            });

            return Ok(ApiResponse<IEnumerable<SalesDto>>.SuccessResult(result, "Sales representatives retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving sales representatives");
            return StatusCode(500, ApiResponse<IEnumerable<SalesDto>>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Get all project managers
    /// </summary>
    /// <returns>List of project managers</returns>
    [HttpGet("project-managers")]
    public async Task<ActionResult<ApiResponse<IEnumerable<ProjectManagerDto>>>> GetProjectManagers()
    {
        try
        {
            var managers = await _unitOfWork.ProjectManagers.FindAsync(pm => pm.IsActive);
            var result = managers.Select(pm => new ProjectManagerDto
            {
                Id = pm.Id,
                Name = pm.Name,
                Email = pm.Email,
                IsActive = pm.IsActive,
                CreatedAt = pm.CreatedAt,
                UpdatedAt = pm.UpdatedAt
            });

            return Ok(ApiResponse<IEnumerable<ProjectManagerDto>>.SuccessResult(result, "Project managers retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving project managers");
            return StatusCode(500, ApiResponse<IEnumerable<ProjectManagerDto>>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Get all products
    /// </summary>
    /// <returns>List of products</returns>
    [HttpGet("products")]
    public async Task<ActionResult<ApiResponse<IEnumerable<ProductDto>>>> GetProducts()
    {
        try
        {
            var products = await _unitOfWork.Products.FindAsync(p => p.IsActive);
            var result = products.Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Category = p.Category,
                UnitOfMeasure = p.UnitOfMeasure,
                IsActive = p.IsActive,
                CreatedAt = p.CreatedAt,
                UpdatedAt = p.UpdatedAt
            });

            return Ok(ApiResponse<IEnumerable<ProductDto>>.SuccessResult(result, "Products retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving products");
            return StatusCode(500, ApiResponse<IEnumerable<ProductDto>>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Get all installation teams
    /// </summary>
    /// <returns>List of installation teams</returns>
    [HttpGet("installation-teams")]
    public async Task<ActionResult<ApiResponse<IEnumerable<InstallationTeamDto>>>> GetInstallationTeams()
    {
        try
        {
            var teams = await _unitOfWork.InstallationTeams.FindAsync(t => t.IsActive);
            var result = teams.Select(t => new InstallationTeamDto
            {
                Id = t.Id,
                Name = t.Name,
                Type = t.Type,
                Contact = t.Contact,
                IsActive = t.IsActive,
                CreatedAt = t.CreatedAt,
                UpdatedAt = t.UpdatedAt
            });

            return Ok(ApiResponse<IEnumerable<InstallationTeamDto>>.SuccessResult(result, "Installation teams retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving installation teams");
            return StatusCode(500, ApiResponse<IEnumerable<InstallationTeamDto>>.ErrorResult("An unexpected error occurred"));
        }
    }
}

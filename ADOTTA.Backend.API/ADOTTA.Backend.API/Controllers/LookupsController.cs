using ADOTTA.Backend.Core.Interfaces;
using ADOTTA.Backend.Shared.DTOs.Common;
using ADOTTA.Backend.Shared.DTOs.Lookups;
using ADOTTA.Backend.Shared.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ADOTTA.Backend.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class LookupsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<LookupsController> _logger;

    public LookupsController(IUnitOfWork unitOfWork, ILogger<LookupsController> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    /// <summary>
    /// Get all project states
    /// </summary>
    /// <returns>List of project states</returns>
    [HttpGet("project-states")]
    public async Task<ActionResult<ApiResponse<IEnumerable<LookupDto>>>> GetProjectStates()
    {
        try
        {
            var states = await _unitOfWork.ProjectStates.GetAllAsync();
            var dtos = states.Select(s => new LookupDto { Id = s.Id, Name = s.Name, Code = s.Code });
            return Ok(ApiResponse<IEnumerable<LookupDto>>.SuccessResult(dtos, "Project states retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving project states");
            return StatusCode(500, ApiResponse<IEnumerable<LookupDto>>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Get all project cities
    /// </summary>
    /// <returns>List of project cities</returns>
    [HttpGet("project-cities")]
    public async Task<ActionResult<ApiResponse<IEnumerable<LookupDto>>>> GetProjectCities()
    {
        try
        {
            var cities = await _unitOfWork.ProjectCities.GetAllAsync();
            var dtos = cities.Select(c => new LookupDto { Id = c.Id, Name = c.Name, Code = c.Name });
            return Ok(ApiResponse<IEnumerable<LookupDto>>.SuccessResult(dtos, "Project cities retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving project cities");
            return StatusCode(500, ApiResponse<IEnumerable<LookupDto>>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Get all technical teams
    /// </summary>
    /// <returns>List of technical teams</returns>
    [HttpGet("technical-teams")]
    public async Task<ActionResult<ApiResponse<IEnumerable<LookupDto>>>> GetTechnicalTeams()
    {
        try
        {
            var teams = await _unitOfWork.TechnicalTeams.GetAllAsync();
            var dtos = teams.Select(t => new LookupDto { Id = t.Id, Name = t.Name, Code = t.Name });
            return Ok(ApiResponse<IEnumerable<LookupDto>>.SuccessResult(dtos, "Technical teams retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving technical teams");
            return StatusCode(500, ApiResponse<IEnumerable<LookupDto>>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Get all APL teams
    /// </summary>
    /// <returns>List of APL teams</returns>
    [HttpGet("apl-teams")]
    public async Task<ActionResult<ApiResponse<IEnumerable<LookupDto>>>> GetAplTeams()
    {
        try
        {
            var teams = await _unitOfWork.AplTeams.GetAllAsync();
            var dtos = teams.Select(t => new LookupDto { Id = t.Id, Name = t.Name, Code = t.Name });
            return Ok(ApiResponse<IEnumerable<LookupDto>>.SuccessResult(dtos, "APL teams retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving APL teams");
            return StatusCode(500, ApiResponse<IEnumerable<LookupDto>>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Get all sales
    /// </summary>
    /// <returns>List of sales</returns>
    [HttpGet("sales")]
    public async Task<ActionResult<ApiResponse<IEnumerable<LookupDto>>>> GetSales()
    {
        try
        {
            var sales = await _unitOfWork.Sales.GetAllAsync();
            var dtos = sales.Select(s => new LookupDto { Id = s.Id, Name = s.Name, Code = s.Name });
            return Ok(ApiResponse<IEnumerable<LookupDto>>.SuccessResult(dtos, "Sales retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving sales");
            return StatusCode(500, ApiResponse<IEnumerable<LookupDto>>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Get all project managers
    /// </summary>
    /// <returns>List of project managers</returns>
    [HttpGet("project-managers")]
    public async Task<ActionResult<ApiResponse<IEnumerable<LookupDto>>>> GetProjectManagers()
    {
        try
        {
            var managers = await _unitOfWork.ProjectManagers.GetAllAsync();
            var dtos = managers.Select(m => new LookupDto { Id = m.Id, Name = m.Name, Code = m.Name });
            return Ok(ApiResponse<IEnumerable<LookupDto>>.SuccessResult(dtos, "Project managers retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving project managers");
            return StatusCode(500, ApiResponse<IEnumerable<LookupDto>>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Get all products
    /// </summary>
    /// <returns>List of products</returns>
    [HttpGet("products")]
    public async Task<ActionResult<ApiResponse<IEnumerable<LookupDto>>>> GetProducts()
    {
        try
        {
            var products = await _unitOfWork.Products.GetAllAsync();
            var dtos = products.Select(p => new LookupDto { Id = p.Id, Name = p.Name, Code = p.Name });
            return Ok(ApiResponse<IEnumerable<LookupDto>>.SuccessResult(dtos, "Products retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving products");
            return StatusCode(500, ApiResponse<IEnumerable<LookupDto>>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Get all installation teams
    /// </summary>
    /// <returns>List of installation teams</returns>
    [HttpGet("installation-teams")]
    public async Task<ActionResult<ApiResponse<IEnumerable<LookupDto>>>> GetInstallationTeams()
    {
        try
        {
            var teams = await _unitOfWork.InstallationTeams.GetAllAsync();
            var dtos = teams.Select(t => new LookupDto { Id = t.Id, Name = t.Name, Code = t.Name });
            return Ok(ApiResponse<IEnumerable<LookupDto>>.SuccessResult(dtos, "Installation teams retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving installation teams");
            return StatusCode(500, ApiResponse<IEnumerable<LookupDto>>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Get all teams
    /// </summary>
    /// <returns>List of teams</returns>
    [HttpGet("teams")]
    public async Task<ActionResult<ApiResponse<IEnumerable<TeamLookupDto>>>> GetTeams()
    {
        try
        {
            var teams = await _unitOfWork.Teams.GetAllAsync();
            var dtos = teams.Select(t => new TeamLookupDto 
            { 
                Id = t.Id, 
                Name = t.Name, 
                Code = t.Code, 
                TeamType = t.TeamType.ToString(),
                IsActive = t.IsActive
            });
            return Ok(ApiResponse<IEnumerable<TeamLookupDto>>.SuccessResult(dtos, "Teams retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving teams");
            return StatusCode(500, ApiResponse<IEnumerable<TeamLookupDto>>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Get all user roles
    /// </summary>
    /// <returns>List of user roles</returns>
    [HttpGet("user-roles")]
    public ActionResult<ApiResponse<IEnumerable<LookupDto>>> GetUserRoles()
    {
        try
        {
            var roles = Enum.GetValues<ADOTTA.Backend.Shared.Enums.UserRole>()
                .Select(r => new LookupDto { Id = (int)r, Name = r.ToString(), Code = r.ToString() });
            return Ok(ApiResponse<IEnumerable<LookupDto>>.SuccessResult(roles, "User roles retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving user roles");
            return StatusCode(500, ApiResponse<IEnumerable<LookupDto>>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Get all project statuses
    /// </summary>
    /// <returns>List of project statuses</returns>
    [HttpGet("project-statuses")]
    public ActionResult<ApiResponse<IEnumerable<LookupDto>>> GetProjectStatuses()
    {
        try
        {
            var statuses = Enum.GetValues<ADOTTA.Backend.Shared.Enums.ProjectStatus>()
                .Select(s => new LookupDto { Id = (int)s, Name = s.ToString(), Code = s.ToString() });
            return Ok(ApiResponse<IEnumerable<LookupDto>>.SuccessResult(statuses, "Project statuses retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving project statuses");
            return StatusCode(500, ApiResponse<IEnumerable<LookupDto>>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Get all material categories
    /// </summary>
    /// <returns>List of material categories</returns>
    [HttpGet("material-categories")]
    public ActionResult<ApiResponse<IEnumerable<LookupDto>>> GetMaterialCategories()
    {
        try
        {
            var categories = Enum.GetValues<ADOTTA.Backend.Shared.Enums.MaterialCategory>()
                .Select(c => new LookupDto { Id = (int)c, Name = c.ToString(), Code = c.ToString() });
            return Ok(ApiResponse<IEnumerable<LookupDto>>.SuccessResult(categories, "Material categories retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving material categories");
            return StatusCode(500, ApiResponse<IEnumerable<LookupDto>>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Get all order statuses
    /// </summary>
    /// <returns>List of order statuses</returns>
    [HttpGet("order-statuses")]
    public ActionResult<ApiResponse<IEnumerable<LookupDto>>> GetOrderStatuses()
    {
        try
        {
            var statuses = Enum.GetValues<ADOTTA.Backend.Shared.Enums.OrderStatus>()
                .Select(s => new LookupDto { Id = (int)s, Name = s.ToString(), Code = s.ToString() });
            return Ok(ApiResponse<IEnumerable<LookupDto>>.SuccessResult(statuses, "Order statuses retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving order statuses");
            return StatusCode(500, ApiResponse<IEnumerable<LookupDto>>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Get all timesheet categories
    /// </summary>
    /// <returns>List of timesheet categories</returns>
    [HttpGet("timesheet-categories")]
    public ActionResult<ApiResponse<IEnumerable<LookupDto>>> GetTimesheetCategories()
    {
        try
        {
            var categories = Enum.GetValues<ADOTTA.Backend.Shared.Enums.TimesheetCategory>()
                .Select(c => new LookupDto { Id = (int)c, Name = c.ToString(), Code = c.ToString() });
            return Ok(ApiResponse<IEnumerable<LookupDto>>.SuccessResult(categories, "Timesheet categories retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving timesheet categories");
            return StatusCode(500, ApiResponse<IEnumerable<LookupDto>>.ErrorResult("An unexpected error occurred"));
        }
    }
}

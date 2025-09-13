using ADOTTA.Backend.Core.Interfaces;
using ADOTTA.Backend.Shared.DTOs.Common;
using ADOTTA.Backend.Shared.DTOs.Projects;
using ADOTTA.Backend.Shared.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ADOTTA.Backend.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProjectsController : ControllerBase
{
    private readonly IProjectService _projectService;
    private readonly ILogger<ProjectsController> _logger;

    public ProjectsController(IProjectService projectService, ILogger<ProjectsController> logger)
    {
        _projectService = projectService;
        _logger = logger;
    }

    /// <summary>
    /// Get all projects with pagination and filtering
    /// </summary>
    /// <param name="query">Pagination and search parameters</param>
    /// <returns>Paginated list of projects</returns>
    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<ProjectDto>>>> GetProjects([FromQuery] PagedQuery query)
    {
        try
        {
            var result = await _projectService.GetProjectsAsync(query);
            return Ok(ApiResponse<PagedResult<ProjectDto>>.SuccessResult(result, "Projects retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving projects");
            return StatusCode(500, ApiResponse<PagedResult<ProjectDto>>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Get project by ID
    /// </summary>
    /// <param name="id">Project ID</param>
    /// <returns>Project details</returns>
    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<ProjectDto>>> GetProject(int id)
    {
        try
        {
            var project = await _projectService.GetProjectByIdAsync(id);
            if (project == null)
            {
                return NotFound(ApiResponse<ProjectDto>.ErrorResult("Project not found"));
            }

            return Ok(ApiResponse<ProjectDto>.SuccessResult(project, "Project retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving project with ID: {ProjectId}", id);
            return StatusCode(500, ApiResponse<ProjectDto>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Create a new project
    /// </summary>
    /// <param name="dto">Project creation data</param>
    /// <returns>Created project</returns>
    [HttpPost]
    public async Task<ActionResult<ApiResponse<ProjectDto>>> CreateProject([FromBody] CreateProjectDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<ProjectDto>.ErrorResult("Invalid request data",
                    ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
            }

            var project = await _projectService.CreateProjectAsync(dto);
            return CreatedAtAction(nameof(GetProject), new { id = project.Id }, 
                ApiResponse<ProjectDto>.SuccessResult(project, "Project created successfully"));
        }
        catch (ConflictException ex)
        {
            _logger.LogWarning("Project creation failed: {Reason}", ex.Message);
            return Conflict(ApiResponse<ProjectDto>.ErrorResult(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating project");
            return StatusCode(500, ApiResponse<ProjectDto>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Update an existing project
    /// </summary>
    /// <param name="id">Project ID</param>
    /// <param name="dto">Project update data</param>
    /// <returns>Updated project</returns>
    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<ProjectDto>>> UpdateProject(int id, [FromBody] UpdateProjectDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<ProjectDto>.ErrorResult("Invalid request data",
                    ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
            }

            if (id != dto.Id)
            {
                return BadRequest(ApiResponse<ProjectDto>.ErrorResult("ID mismatch"));
            }

            var project = await _projectService.UpdateProjectAsync(dto);
            return Ok(ApiResponse<ProjectDto>.SuccessResult(project, "Project updated successfully"));
        }
        catch (NotFoundException ex)
        {
            _logger.LogWarning("Project update failed: {Reason}", ex.Message);
            return NotFound(ApiResponse<ProjectDto>.ErrorResult(ex.Message));
        }
        catch (ConflictException ex)
        {
            _logger.LogWarning("Project update failed: {Reason}", ex.Message);
            return Conflict(ApiResponse<ProjectDto>.ErrorResult(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating project with ID: {ProjectId}", id);
            return StatusCode(500, ApiResponse<ProjectDto>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Delete a project
    /// </summary>
    /// <param name="id">Project ID</param>
    /// <returns>Success status</returns>
    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse>> DeleteProject(int id)
    {
        try
        {
            var success = await _projectService.DeleteProjectAsync(id);
            if (success)
            {
                return Ok(ApiResponse.SuccessResult("Project deleted successfully"));
            }
            else
            {
                return NotFound(ApiResponse.ErrorResult("Project not found"));
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting project with ID: {ProjectId}", id);
            return StatusCode(500, ApiResponse.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Update project progress
    /// </summary>
    /// <param name="dto">Progress update data</param>
    /// <returns>Success status</returns>
    [HttpPut("{id}/progress")]
    public async Task<ActionResult<ApiResponse>> UpdateProgress([FromBody] ProjectProgressDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse.ErrorResult("Invalid request data",
                    ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
            }

            var success = await _projectService.UpdateProjectProgressAsync(dto);
            if (success)
            {
                return Ok(ApiResponse.SuccessResult("Project progress updated successfully"));
            }
            else
            {
                return NotFound(ApiResponse.ErrorResult("Project not found"));
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating project progress for ID: {ProjectId}", dto.Id);
            return StatusCode(500, ApiResponse.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Update project status
    /// </summary>
    /// <param name="dto">Status update data</param>
    /// <returns>Success status</returns>
    [HttpPut("{id}/status")]
    public async Task<ActionResult<ApiResponse>> UpdateStatus([FromBody] ProjectStatusDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse.ErrorResult("Invalid request data",
                    ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
            }

            var success = await _projectService.UpdateProjectStatusAsync(dto);
            if (success)
            {
                return Ok(ApiResponse.SuccessResult("Project status updated successfully"));
            }
            else
            {
                return NotFound(ApiResponse.ErrorResult("Project not found"));
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating project status for ID: {ProjectId}", dto.Id);
            return StatusCode(500, ApiResponse.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Get projects by customer
    /// </summary>
    /// <param name="customerId">Customer ID</param>
    /// <returns>List of projects for the customer</returns>
    [HttpGet("by-customer/{customerId}")]
    public async Task<ActionResult<ApiResponse<IEnumerable<ProjectDto>>>> GetProjectsByCustomer(int customerId)
    {
        try
        {
            var projects = await _projectService.GetProjectsByCustomerAsync(customerId);
            return Ok(ApiResponse<IEnumerable<ProjectDto>>.SuccessResult(projects, "Projects retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving projects for customer ID: {CustomerId}", customerId);
            return StatusCode(500, ApiResponse<IEnumerable<ProjectDto>>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Get projects by status
    /// </summary>
    /// <param name="status">Project status</param>
    /// <returns>List of projects with the specified status</returns>
    [HttpGet("by-status/{status}")]
    public async Task<ActionResult<ApiResponse<IEnumerable<ProjectDto>>>> GetProjectsByStatus(string status)
    {
        try
        {
            var projects = await _projectService.GetProjectsByStatusAsync(status);
            return Ok(ApiResponse<IEnumerable<ProjectDto>>.SuccessResult(projects, "Projects retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving projects with status: {Status}", status);
            return StatusCode(500, ApiResponse<IEnumerable<ProjectDto>>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Get project by commessa number
    /// </summary>
    /// <param name="commessaNumber">Commessa number</param>
    /// <returns>Project details</returns>
    [HttpGet("by-commessa/{commessaNumber}")]
    public async Task<ActionResult<ApiResponse<ProjectDto>>> GetProjectByCommessa(string commessaNumber)
    {
        try
        {
            var project = await _projectService.GetProjectByCommessaNumberAsync(commessaNumber);
            if (project == null)
            {
                return NotFound(ApiResponse<ProjectDto>.ErrorResult("Project not found"));
            }

            return Ok(ApiResponse<ProjectDto>.SuccessResult(project, "Project retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving project with commessa number: {CommessaNumber}", commessaNumber);
            return StatusCode(500, ApiResponse<ProjectDto>.ErrorResult("An unexpected error occurred"));
        }
    }
}

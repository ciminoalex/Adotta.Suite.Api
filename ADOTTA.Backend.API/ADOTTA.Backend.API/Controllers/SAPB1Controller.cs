using ADOTTA.Backend.Core.Interfaces;
using ADOTTA.Backend.Shared.DTOs.Common;
using ADOTTA.Backend.Shared.DTOs.SAP;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ADOTTA.Backend.API.Controllers;

[ApiController]
[Route("api/sapb1")]
[Authorize]
public class SAPB1Controller : ControllerBase
{
    private readonly ISAPB1HybridService _sapB1Service;
    private readonly ILogger<SAPB1Controller> _logger;

    public SAPB1Controller(ISAPB1HybridService sapB1Service, ILogger<SAPB1Controller> logger)
    {
        _sapB1Service = sapB1Service;
        _logger = logger;
    }

    /// <summary>
    /// Test SAP B1 connection
    /// </summary>
    /// <returns>Connection test result</returns>
    [HttpGet("test-connection")]
    public async Task<ActionResult<ApiResponse<bool>>> TestConnection()
    {
        try
        {
            var isConnected = await _sapB1Service.TestConnectionAsync();
            return Ok(ApiResponse<bool>.SuccessResult(isConnected, 
                isConnected ? "SAP B1 connection successful" : "SAP B1 connection failed"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error testing SAP B1 connection");
            return StatusCode(500, ApiResponse<bool>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Get SAP B1 configuration
    /// </summary>
    /// <returns>SAP B1 configuration</returns>
    [HttpGet("configuration")]
    public async Task<ActionResult<ApiResponse<SAPB1ConfigurationDto>>> GetConfiguration()
    {
        try
        {
            var config = await _sapB1Service.GetConfigurationAsync();
            return Ok(ApiResponse<SAPB1ConfigurationDto>.SuccessResult(config, "Configuration retrieved successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving SAP B1 configuration");
            return StatusCode(500, ApiResponse<SAPB1ConfigurationDto>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Update SAP B1 configuration
    /// </summary>
    /// <param name="config">Configuration to update</param>
    /// <returns>Success status</returns>
    [HttpPut("configuration")]
    public async Task<ActionResult<ApiResponse>> UpdateConfiguration([FromBody] SAPB1ConfigurationDto config)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse.ErrorResult("Invalid request data",
                    ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
            }

            var success = await _sapB1Service.UpdateConfigurationAsync(config);
            if (success)
            {
                return Ok(ApiResponse.SuccessResult("Configuration updated successfully"));
            }
            else
            {
                return BadRequest(ApiResponse.ErrorResult("Configuration update failed"));
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating SAP B1 configuration");
            return StatusCode(500, ApiResponse.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Sync customers from SAP B1
    /// </summary>
    /// <returns>Sync result</returns>
    [HttpPost("sync/customers")]
    public async Task<ActionResult<ApiResponse<SAPB1SyncResultDto>>> SyncCustomers()
    {
        try
        {
            var result = await _sapB1Service.SyncCustomersAsync();
            return Ok(ApiResponse<SAPB1SyncResultDto>.SuccessResult(result, "Customer sync completed"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error syncing customers from SAP B1");
            return StatusCode(500, ApiResponse<SAPB1SyncResultDto>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Sync projects from SAP B1
    /// </summary>
    /// <returns>Sync result</returns>
    [HttpPost("sync/projects")]
    public async Task<ActionResult<ApiResponse<SAPB1SyncResultDto>>> SyncProjects()
    {
        try
        {
            var result = await _sapB1Service.SyncProjectsAsync();
            return Ok(ApiResponse<SAPB1SyncResultDto>.SuccessResult(result, "Project sync completed"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error syncing projects from SAP B1");
            return StatusCode(500, ApiResponse<SAPB1SyncResultDto>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Sync materials from SAP B1
    /// </summary>
    /// <returns>Sync result</returns>
    [HttpPost("sync/materials")]
    public async Task<ActionResult<ApiResponse<SAPB1SyncResultDto>>> SyncMaterials()
    {
        try
        {
            var result = await _sapB1Service.SyncMaterialsAsync();
            return Ok(ApiResponse<SAPB1SyncResultDto>.SuccessResult(result, "Material sync completed"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error syncing materials from SAP B1");
            return StatusCode(500, ApiResponse<SAPB1SyncResultDto>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Sync orders from SAP B1
    /// </summary>
    /// <returns>Sync result</returns>
    [HttpPost("sync/orders")]
    public async Task<ActionResult<ApiResponse<SAPB1SyncResultDto>>> SyncOrders()
    {
        try
        {
            var result = await _sapB1Service.SyncOrdersAsync();
            return Ok(ApiResponse<SAPB1SyncResultDto>.SuccessResult(result, "Order sync completed"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error syncing orders from SAP B1");
            return StatusCode(500, ApiResponse<SAPB1SyncResultDto>.ErrorResult("An unexpected error occurred"));
        }
    }

    /// <summary>
    /// Sync all data from SAP B1
    /// </summary>
    /// <returns>Sync result</returns>
    [HttpPost("sync/all")]
    public async Task<ActionResult<ApiResponse<SAPB1SyncResultDto>>> SyncAll()
    {
        try
        {
            var result = await _sapB1Service.SyncAllAsync();
            return Ok(ApiResponse<SAPB1SyncResultDto>.SuccessResult(result, "Full sync completed"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error performing full sync from SAP B1");
            return StatusCode(500, ApiResponse<SAPB1SyncResultDto>.ErrorResult("An unexpected error occurred"));
        }
    }
}

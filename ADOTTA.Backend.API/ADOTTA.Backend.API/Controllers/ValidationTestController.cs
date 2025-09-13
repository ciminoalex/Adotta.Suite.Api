using Microsoft.AspNetCore.Mvc;
using ADOTTA.Backend.Shared.DTOs.Projects;
using FluentValidation;
using Serilog;

namespace ADOTTA.Backend.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ValidationTestController : ControllerBase
{
    private readonly IValidator<CreateProjectDto> _validator;
    private readonly ILogger<ValidationTestController> _logger;

    public ValidationTestController(IValidator<CreateProjectDto> validator, ILogger<ValidationTestController> logger)
    {
        _validator = validator;
        _logger = logger;
    }

    [HttpPost("test-validation")]
    public async Task<IActionResult> TestValidation([FromBody] CreateProjectDto dto)
    {
        _logger.LogInformation("Testing validation for project: {ProjectName}", dto.Name);

        var validationResult = await _validator.ValidateAsync(dto);
        
        if (!validationResult.IsValid)
        {
            _logger.LogWarning("Validation failed for project: {ProjectName}. Errors: {@Errors}", 
                dto.Name, validationResult.Errors);
            
            return BadRequest(new
            {
                Message = "Validation failed",
                Errors = validationResult.Errors.Select(e => new
                {
                    Property = e.PropertyName,
                    Error = e.ErrorMessage,
                    AttemptedValue = e.AttemptedValue
                })
            });
        }

        _logger.LogInformation("Validation successful for project: {ProjectName}", dto.Name);
        
        return Ok(new
        {
            Message = "Validation successful",
            Project = dto
        });
    }

    [HttpPost("test-exception")]
    public IActionResult TestException()
    {
        _logger.LogError("Testing exception handling");
        throw new InvalidOperationException("This is a test exception");
    }

    [HttpGet("test-logging")]
    public IActionResult TestLogging()
    {
        _logger.LogInformation("Testing info logging");
        _logger.LogWarning("Testing warning logging");
        _logger.LogError("Testing error logging");
        
        return Ok(new { Message = "Logging test completed" });
    }
}

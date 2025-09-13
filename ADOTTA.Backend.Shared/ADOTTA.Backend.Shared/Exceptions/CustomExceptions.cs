namespace ADOTTA.Backend.Shared.Exceptions;

public class ADOTTAException : Exception
{
    public string ErrorCode { get; }
    public object? Details { get; }

    public ADOTTAException(string message, string errorCode = "GENERIC_ERROR", object? details = null) 
        : base(message)
    {
        ErrorCode = errorCode;
        Details = details;
    }

    public ADOTTAException(string message, Exception innerException, string errorCode = "GENERIC_ERROR", object? details = null) 
        : base(message, innerException)
    {
        ErrorCode = errorCode;
        Details = details;
    }
}

public class ValidationException : ADOTTAException
{
    public Dictionary<string, string[]> ValidationErrors { get; }

    public ValidationException(Dictionary<string, string[]> validationErrors) 
        : base("Validation failed", "VALIDATION_ERROR")
    {
        ValidationErrors = validationErrors;
    }
}

public class NotFoundException : ADOTTAException
{
    public NotFoundException(string entityName, object id) 
        : base($"{entityName} with ID {id} was not found", "NOT_FOUND", new { Entity = entityName, Id = id })
    {
    }
}

public class UnauthorizedException : ADOTTAException
{
    public UnauthorizedException(string message = "Unauthorized access") 
        : base(message, "UNAUTHORIZED")
    {
    }
}

public class ForbiddenException : ADOTTAException
{
    public ForbiddenException(string message = "Access forbidden") 
        : base(message, "FORBIDDEN")
    {
    }
}

public class ConflictException : ADOTTAException
{
    public ConflictException(string message, object? details = null) 
        : base(message, "CONFLICT", details)
    {
    }
}

public class SAPB1Exception : ADOTTAException
{
    public string SAPErrorCode { get; }
    public string SAPErrorMessage { get; }

    public SAPB1Exception(string message, string sapErrorCode = "", string sapErrorMessage = "") 
        : base(message, "SAP_B1_ERROR", new { SAPErrorCode = sapErrorCode, SAPErrorMessage = sapErrorMessage })
    {
        SAPErrorCode = sapErrorCode;
        SAPErrorMessage = sapErrorMessage;
    }
}

public class DatabaseException : ADOTTAException
{
    public DatabaseException(string message, Exception? innerException = null) 
        : base(message, "DATABASE_ERROR", innerException)
    {
    }
}

public class ExternalServiceException : ADOTTAException
{
    public string ServiceName { get; }
    public int? StatusCode { get; }

    public ExternalServiceException(string serviceName, string message, int? statusCode = null, Exception? innerException = null) 
        : base(message, "EXTERNAL_SERVICE_ERROR", innerException)
    {
        ServiceName = serviceName;
        StatusCode = statusCode;
    }
}

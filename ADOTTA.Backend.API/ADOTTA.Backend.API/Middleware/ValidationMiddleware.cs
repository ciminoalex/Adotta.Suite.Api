using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Text.Json;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace ADOTTA.Backend.API.Middleware;

public class ValidationMiddleware
{
    private readonly RequestDelegate _next;

    public ValidationMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Skip validation for GET requests and static files
        if (context.Request.Method == "GET" || 
            context.Request.Path.StartsWithSegments("/swagger") ||
            context.Request.Path.StartsWithSegments("/health"))
        {
            await _next(context);
            return;
        }

        // Check if the request has a body
        if (context.Request.ContentLength > 0 && 
            context.Request.ContentType?.StartsWith("application/json") == true)
        {
            context.Request.EnableBuffering();
            
            var originalBodyStream = context.Response.Body;
            using var responseBody = new MemoryStream();
            context.Response.Body = responseBody;

            await _next(context);

            // Restore original response body
            context.Response.Body = originalBodyStream;
            
            // Copy response body back
            responseBody.Seek(0, SeekOrigin.Begin);
            var responseBodyText = await new StreamReader(responseBody).ReadToEndAsync();
            await context.Response.WriteAsync(responseBodyText);
        }
        else
        {
            await _next(context);
        }
    }
}

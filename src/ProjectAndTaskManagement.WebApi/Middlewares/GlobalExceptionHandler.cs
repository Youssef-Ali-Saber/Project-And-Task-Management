using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ProjectAndTaskManagement.Application.Common.Exceptions;

namespace ProjectAndTaskManagement.WebApi.Middlewares;

public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, 
        Exception exception, 
        CancellationToken cancellationToken)
    {
        // Determine status code based on exception type
        var statusCode = exception switch
        {
            CustomValidationException => StatusCodes.Status400BadRequest,
            UnauthorizedAccessException => StatusCodes.Status401Unauthorized,
            _ => StatusCodes.Status500InternalServerError
        };

        // Log appropriately (Only 500 errors are true server errors)
        if (statusCode == StatusCodes.Status500InternalServerError)
        {
            logger.LogError(exception, "An unhandled server exception occurred: {Message}", exception.Message);
        }
        else
        {
            logger.LogWarning("A client-side error occurred ({StatusCode}): {Message}", statusCode, exception.Message);
        }

        httpContext.Response.StatusCode = statusCode;

        // Construct the standardized ProblemDetails response using a switch expression
        var problemDetails = exception switch
        {
            CustomValidationException valEx => new ProblemDetails
            {
                Status = statusCode,
                Type = "https://tools.ietf.org/html/rfc7231#section-6.5.1",
                Title = "Validation Failed",
                Detail = "One or more input fields are invalid.",
                Extensions = { ["errors"] = valEx.Errors } // Directly populate Extensions
            },
            UnauthorizedAccessException => new ProblemDetails
            {
                Status = statusCode,
                Type = "https://tools.ietf.org/html/rfc7235#section-3.1",
                Title = "Unauthorized",
                Detail = "You are not authorized to access this resource."
            },
            // Fallback for 500 Internal Server Errors
            _ => new ProblemDetails
            {
                Status = statusCode,
                Type = "https://tools.ietf.org/html/rfc7231#section-6.6.1",
                Title = "Internal Server Error",
                Detail = "An unexpected error occurred on the server. Please try again later."
            }
        };

        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);
        
        return true;
    }
}
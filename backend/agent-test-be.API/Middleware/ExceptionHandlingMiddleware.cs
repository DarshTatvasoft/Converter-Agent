using System.Net;
using System.Text.Json;
using agent_test_be.Services.Common;

namespace agent_test_be.API.Middleware;

/// <summary>
/// Global exception handling middleware
/// </summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    /// <summary>
    /// Constructor
    /// </summary>
    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    /// <summary>
    /// Invoke middleware
    /// </summary>
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An unhanded exception occurred");
            await HandleExceptionAsync(context, ex);
        }
    }

    /// <summary>
    /// Handle exception and return appropriate response
    /// </summary>
    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var response = new
        {
            success = false,
            statusCode = context.Response.StatusCode,
            message = "An error occurred while processing your request",
            timestamp = DateTime.UtcNow
        };

        switch (exception)
        {
            case KeyNotFoundException:
                context.Response.StatusCode = (int)HttpStatusCode.NotFound;
                response = new
                {
                    success = false,
                    statusCode = (int)HttpStatusCode.NotFound,
                    message = exception.Message,
                    timestamp = DateTime.UtcNow
                };
                break;

            case ArgumentException:
                context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                response = new
                {
                    success = false,
                    statusCode = (int)HttpStatusCode.BadRequest,
                    message = exception.Message,
                    timestamp = DateTime.UtcNow
                };
                break;

            case UnauthorizedAccessException:
                context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                response = new
                {
                    success = false,
                    statusCode = (int)HttpStatusCode.Unauthorized,
                    message = "Unauthorized access",
                    timestamp = DateTime.UtcNow
                };
                break;

            default:
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                response = new
                {
                    success = false,
                    statusCode = (int)HttpStatusCode.InternalServerError,
                    message = "Internal server error",
                    timestamp = DateTime.UtcNow
                };
                break;
        }

        return context.Response.WriteAsJsonAsync(response);
    }
}

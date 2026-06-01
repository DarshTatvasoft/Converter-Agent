using Microsoft.AspNetCore.Mvc;
using agent_test_be.Services.Common;

namespace agent_test_be.API.Controllers;

/// <summary>
/// Base controller with common functionality
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class BaseController : ControllerBase
{
    /// <summary>
    /// Return success response
    /// </summary>
    protected IActionResult SuccessResponse<T>(T data, string message = "Success", int statusCode = 200)
    {
        return StatusCode(statusCode, ApiResponse<T>.SuccessResponse(data, message, statusCode));
    }

    /// <summary>
    /// Return error response
    /// </summary>
    protected IActionResult ErrorResponse(string message, int statusCode = 400, object? errors = null)
    {
        return StatusCode(statusCode, ApiResponse<object>.ErrorResponse(message, statusCode, errors));
    }

    /// <summary>
    /// Return not found response
    /// </summary>
    protected IActionResult NotFoundResponse(string message = "Resource not found")
    {
        return NotFound(ApiResponse<object>.ErrorResponse(message, 404));
    }

    /// <summary>
    /// Return bad request response
    /// </summary>
    protected IActionResult BadRequestResponse(string message = "Bad request", object? errors = null)
    {
        return BadRequest(ApiResponse<object>.ErrorResponse(message, 400, errors));
    }
}

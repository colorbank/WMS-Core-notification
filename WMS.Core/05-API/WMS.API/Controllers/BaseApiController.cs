using Microsoft.AspNetCore.Mvc;

namespace WMS.API.Controllers;

/// <summary>
/// Base API Controller with common functionality
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
[Produces("application/json")]
public abstract class BaseApiController : ControllerBase
{
    /// <summary>
    /// Returns success response with data
    /// </summary>
    protected IActionResult Success<T>(T data, string? message = null)
    {
        return Ok(new
        {
            Success = true,
            Message = message,
            Data = data
        });
    }

    /// <summary>
    /// Returns success response without data
    /// </summary>
    protected IActionResult Success(string? message = null)
    {
        return Ok(new
        {
            Success = true,
            Message = message
        });
    }

    /// <summary>
    /// Returns error response
    /// </summary>
    protected IActionResult Error(string message, int statusCode = 400)
    {
        return StatusCode(statusCode, new
        {
            Success = false,
            Message = message
        });
    }

    /// <summary>
    /// Returns validation error response
    /// </summary>
    protected IActionResult ValidationError(string message)
    {
        return BadRequest(new
        {
            Success = false,
            Message = message
        });
    }

    /// <summary>
    /// Returns not found response
    /// </summary>
    protected IActionResult NotFoundResponse(string message = "Resource not found")
    {
        return NotFound(new
        {
            Success = false,
            Message = message
        });
    }
}

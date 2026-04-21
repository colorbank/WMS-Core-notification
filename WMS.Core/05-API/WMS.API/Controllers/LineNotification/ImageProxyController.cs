using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace WMS.API.Controllers.LineNotification;

/// <summary>
/// Image Proxy Controller สำหรับแปลง HTTP images เป็น HTTPS
/// รองรับการดึงรูปจาก Legacy Web Form Site (HTTP)
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/imageproxy")]
public class ImageProxyController : ControllerBase
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IMemoryCache _cache;
    private readonly ILogger<ImageProxyController> _logger;

    public ImageProxyController(
        IHttpClientFactory httpClientFactory,
        IMemoryCache cache,
        ILogger<ImageProxyController> logger)
    {
        _httpClientFactory = httpClientFactory;
        _cache = cache;
        _logger = logger;
    }

    /// <summary>
    /// Proxy endpoint สำหรับดึงรูปจาก HTTP และส่งกลับเป็น HTTPS
    /// </summary>
    /// <param name="url">Original HTTP URL ของรูปภาพ</param>
    /// <returns>Image file</returns>
    [HttpGet]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetImage([FromQuery] string url)
    {
        try
        {
            // Validate input
            if (string.IsNullOrEmpty(url))
            {
                _logger.LogWarning("Image proxy called with empty URL");
                return BadRequest("URL parameter is required");
            }

            // Validate URL format
            if (!Uri.TryCreate(url, UriKind.Absolute, out var uri))
            {
                _logger.LogWarning("Invalid URL format: {Url}", url);
                return BadRequest("Invalid URL format");
            }

            // Check cache first
            var cacheKey = $"img_{url.GetHashCode()}";
            if (_cache.TryGetValue(cacheKey, out byte[]? cachedImage))
            {
                _logger.LogInformation("Serving cached image: {Url}", url);
                return File(cachedImage!, GetContentType(url));
            }

            // Fetch image from HTTP source
            var httpClient = _httpClientFactory.CreateClient();
            httpClient.Timeout = TimeSpan.FromSeconds(30);

            _logger.LogInformation("Fetching image from: {Url}", url);
            var response = await httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("Failed to fetch image: {Url} - Status: {StatusCode}", 
                    url, response.StatusCode);
                return NotFound($"Image not found: {url}");
            }

            var imageBytes = await response.Content.ReadAsByteArrayAsync();
            var contentType = GetContentType(url);

            // Cache for 1 hour (sliding) + 2 hours (absolute)
            var cacheOptions = new MemoryCacheEntryOptions()
                .SetSlidingExpiration(TimeSpan.FromHours(1))
                .SetAbsoluteExpiration(TimeSpan.FromHours(2))
                .SetSize(imageBytes.Length);

            _cache.Set(cacheKey, imageBytes, cacheOptions);

            _logger.LogInformation("Fetched and cached image: {Url} ({Size} bytes)", 
                url, imageBytes.Length);

            return File(imageBytes, contentType);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "HTTP error fetching image: {Url}", url);
            return StatusCode(500, "Error fetching image from source");
        }
        catch (TaskCanceledException ex)
        {
            _logger.LogError(ex, "Timeout fetching image: {Url}", url);
            return StatusCode(504, "Timeout fetching image");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error proxying image: {Url}", url);
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// กำหนด Content-Type ตามนามสกุลไฟล์
    /// </summary>
    private string GetContentType(string url)
    {
        try
        {
            var extension = Path.GetExtension(url).ToLower();
            return extension switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                _ => "image/jpeg" // Default to JPEG
            };
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error determining content type for URL: {Url}", url);
            return "image/jpeg"; // Safe default
        }
    }
}

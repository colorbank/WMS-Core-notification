using Microsoft.Extensions.Options;
using System.Net;
using WMS.Business.Services.LineNotification.Interfaces;
using WMS.Framework.Configurations;

namespace WMS.API.Middleware;

/// <summary>
/// Middleware สำหรับตรวจสอบ API Key authentication
/// Phase 3: ใช้ INotifyConfigService เพื่อดึง TokenKey จาก database
/// ใช้สำหรับป้องกันการเข้าถึง LINE Notification endpoints
/// </summary>
public class LineApiKeyMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<LineApiKeyMiddleware> _logger;
    private const string API_KEY_HEADER = "X-API-Key";  // ? เปลี่ยนจาก X-API-Token เป็น X-API-Key

    public LineApiKeyMiddleware(
        RequestDelegate next,
        ILogger<LineApiKeyMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    /// <summary>
    /// ตรวจสอบ API Key authentication
    /// Phase 3: ดึง TokenKey จาก database แทน appsettings.json
    /// </summary>
    /// <param name="context">HTTP context</param>
    /// <param name="notifyConfigService">Service สำหรับดึง config จาก database</param>
    public async Task InvokeAsync(HttpContext context, INotifyConfigService notifyConfigService)
    {
        // ตรวจสอบเฉพาะ LINE endpoints
        var path = context.Request.Path.Value?.ToLower() ?? string.Empty;
        
        if (!path.Contains("/line-notification") && !path.Contains("/line-webhook"))
        {
            await _next(context);
            return;
        }

        // ข้าม health check endpoint
        if (path.Contains("/health"))
        {
            await _next(context);
            return;
        }

        // ข้าม webhook callback (มี LINE signature validation แทน)
        if (path.Contains("/line-webhook/callback"))
        {
            await _next(context);
            return;
        }

        // ตรวจสอบ API Key
        if (!context.Request.Headers.TryGetValue(API_KEY_HEADER, out var apiKeyHeader))
        {
            _logger.LogWarning("Missing API Key header for path: {Path}", path);
            context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
            await context.Response.WriteAsJsonAsync(new
            {
                error = "Unauthorized",
                message = $"Missing {API_KEY_HEADER} header"
            });
            return;
        }

        var providedApiKey = apiKeyHeader.ToString();

        // Phase 3: ดึง TokenKey จาก database (มี cache 60 นาที)
        string validApiKey;
        try
        {
            var config = await notifyConfigService.GetConfigAsync();
            validApiKey = config.TokenKey;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to load API configuration from database");
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            await context.Response.WriteAsJsonAsync(new
            {
                error = "Configuration Error",
                message = "Failed to load API configuration"
            });
            return;
        }

        if (string.IsNullOrEmpty(validApiKey))
        {
            _logger.LogError("API TokenKey not found in database configuration");
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            await context.Response.WriteAsJsonAsync(new
            {
                error = "Configuration Error",
                message = "API Key not configured"
            });
            return;
        }

        if (!providedApiKey.Equals(validApiKey, StringComparison.Ordinal))
        {
            _logger.LogWarning("Invalid API Key provided for path: {Path}", path);
            context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
            await context.Response.WriteAsJsonAsync(new
            {
                error = "Unauthorized",
                message = "Invalid API Key"
            });
            return;
        }

        // API Key valid, continue
        _logger.LogDebug("API Key validated successfully for path: {Path}", path);
        await _next(context);
    }
}

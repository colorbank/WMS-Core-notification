namespace WMS.API.Extensions;

/// <summary>
/// Extension methods สำหรับ Middleware registration
/// </summary>
public static class MiddlewareExtensions
{
    /// <summary>
    /// เพิ่ม LINE API Key Authentication Middleware
    /// </summary>
    public static IApplicationBuilder UseLineApiKeyAuthentication(this IApplicationBuilder app)
    {
        return app.UseMiddleware<WMS.API.Middleware.LineApiKeyMiddleware>();
    }
}

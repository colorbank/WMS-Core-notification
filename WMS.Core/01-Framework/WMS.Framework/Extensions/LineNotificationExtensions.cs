using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Polly;
using Polly.Extensions.Http;
using System.Net.Http;

namespace WMS.Framework.Extensions;

/// <summary>
/// Extension Methods สำหรับ DI Setup ของ LINE Notification System
/// Phase 2: ลบการ Configure จาก appsettings.json เพราะใช้ database แทน
/// </summary>
public static class LineNotificationExtensions
{
    /// <summary>
    /// เพิ่ม LINE Notification services ลงใน DI container
    /// Phase 2: เหลือแค่ HttpClient configuration (ไม่ต้อง bind config จาก appsettings.json)
    /// </summary>
    /// <param name="services">IServiceCollection instance</param>
    /// <param name="configuration">IConfiguration instance (ไม่ใช้แล้ว แต่เก็บไว้เพื่อ backward compatibility)</param>
    /// <returns>IServiceCollection สำหรับ method chaining</returns>
    public static IServiceCollection AddLineNotification(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Phase 2: ลบ Configuration Binding
        // เดิม: services.Configure<LineNotificationConfig>(configuration.GetSection("LineNotification"));
        // ตอนนี้: ใช้ INotifyConfigService ดึงจาก database แทน

        // Register HttpClient with Retry Policy (Polly)
        // ส่วนนี้ยังคงใช้งานอยู่
        services.AddHttpClient("LineApiClient")
            .AddPolicyHandler(GetRetryPolicy());

        return services;
    }

    /// <summary>
    /// สร้าง Retry Policy สำหรับ HttpClient
    /// - Retry 3 ครั้ง
    /// - Exponential backoff (2^retry seconds)
    /// - จัดการกับ transient errors (5xx, timeouts)
    /// </summary>
    private static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy()
    {
        return HttpPolicyExtensions
            .HandleTransientHttpError() // 5xx หรือ 408
            .WaitAndRetryAsync(
                retryCount: 3,
                sleepDurationProvider: retryAttempt =>
                    TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
                onRetry: (outcome, timespan, retryCount, context) =>
                {
                    // Log retry attempts (optional)
                    // ถ้าต้องการ log สามารถ inject ILogger ได้
                });
    }
}

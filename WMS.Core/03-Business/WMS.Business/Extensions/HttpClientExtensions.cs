using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Polly;
using Polly.Extensions.Http;

namespace WMS.Business.Extensions;

/// <summary>
/// Extension methods สำหรับการ configure HttpClient with Polly policies
/// </summary>
public static class HttpClientExtensions
{
    /// <summary>
    /// เพิ่ม HttpClient สำหรับ LINE Notification พร้อม Polly policies
    /// </summary>
    public static IServiceCollection AddLineNotificationHttpClient(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var baseUrl = configuration["LineNotification:BaseUrl"] ?? "http://localhost:5000";

        services.AddHttpClient("LineNotificationClient", client =>
        {
            client.BaseAddress = new Uri(baseUrl);
            // ? เพิ่ม Timeout เป็น 5 นาที (300 วินาที) สำหรับการส่งรูปหลายใบ
            client.Timeout = TimeSpan.FromSeconds(300);
        })
        .AddPolicyHandler(GetRetryPolicy())
        .AddPolicyHandler(GetCircuitBreakerPolicy());

        return services;
    }

    /// <summary>
    /// Retry Policy: Exponential Backoff สำหรับ transient errors
    /// </summary>
    private static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy()
    {
        return HttpPolicyExtensions
            .HandleTransientHttpError()
            .OrResult(msg => msg.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
            .WaitAndRetryAsync(
                retryCount: 3,
                sleepDurationProvider: retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
                onRetry: (outcome, timespan, retryAttempt, context) =>
                {
                    Console.WriteLine($"[Polly Retry] Attempt {retryAttempt} after {timespan.TotalSeconds}s delay. Status: {outcome.Result?.StatusCode}");
                });
    }

    /// <summary>
    /// Circuit Breaker Policy: ป้องกันการ call API ที่มีปัญหาซ้ำๆ
    /// </summary>
    private static IAsyncPolicy<HttpResponseMessage> GetCircuitBreakerPolicy()
    {
        return HttpPolicyExtensions
            .HandleTransientHttpError()
            .CircuitBreakerAsync(
                handledEventsAllowedBeforeBreaking: 5,
                durationOfBreak: TimeSpan.FromSeconds(30),
                onBreak: (outcome, duration) =>
                {
                    Console.WriteLine($"[Polly Circuit Breaker] Circuit opened for {duration.TotalSeconds}s. Status: {outcome.Result?.StatusCode}");
                },
                onReset: () =>
                {
                    Console.WriteLine("[Polly Circuit Breaker] Circuit closed. Resuming normal operations.");
                });
    }
}

using System.Text.Json;
using System.Net.Http.Json;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using WMS.Framework.Interfaces.Notification;
using WMS.Business.Services.LineNotification.Interfaces;
using WMS.Model.DTOs.Notification;
using WMS.Model.DTOs.Config;
using WMS.Framework.Common;
using WMS.Framework.Models.Notification;

namespace WMS.Business.Services.BackgroundServices;

/// <summary>
/// Background Service สำหรับประมวลผลและส่ง LINE Notification แบบ Queue-based
/// ทำงานแบบ Loop ตามช่วงเวลาที่กำหนดใน NotifyConfig
/// </summary>
public class LineNotificationProcessorService : BackgroundService
{
    private readonly INotifyOutboxRepository _repository;
    private readonly INotifyConfigService _configService;  // ? เปลี่ยนเป็น Interface
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<LineNotificationProcessorService> _logger;
    private readonly IServiceProvider _serviceProvider;

    public LineNotificationProcessorService(
        INotifyOutboxRepository repository,
        INotifyConfigService configService,  // ? เปลี่ยนเป็น Interface
        IHttpClientFactory httpClientFactory,
        ILogger<LineNotificationProcessorService> logger,
        IServiceProvider serviceProvider)
    {
        _repository = repository;
        _configService = configService;
        _httpClientFactory = httpClientFactory;
        _logger = logger;
        _serviceProvider = serviceProvider;
        
        // ?? เพิ่ม debug log ใน constructor
        _logger.LogWarning("=== LineNotificationProcessorService Constructor Called ===");
        _logger.LogWarning("Repository: {Repository}", _repository?.GetType().Name ?? "NULL");
        _logger.LogWarning("ConfigService: {ConfigService}", _configService?.GetType().Name ?? "NULL");
        _logger.LogWarning("HttpClientFactory: {HttpClientFactory}", _httpClientFactory?.GetType().Name ?? "NULL");
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // ?? เพิ่ม debug log ตอนเริ่มต้น
        _logger.LogWarning("=== ExecuteAsync Called - Background Service Starting ===");
        _logger.LogInformation("LINE Notification Processor Service started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                // อ่าน config ทุกรอบ (กรณีมีการเปลี่ยนแปลงในฐานข้อมูล)
                var config = await _configService.GetConfigAsync();
                
                if (config == null)
                {
                    _logger.LogError("NotifyConfig not found. Service will retry in 60 seconds.");
                    await Task.Delay(TimeSpan.FromSeconds(60), stoppingToken);
                    continue;
                }

                // ? ตรวจสอบว่าเปิดการส่งอัตโนมัติหรือไม่
                if (!config.ConfEnableAutoSendMSG)
                {
                    _logger.LogInformation(
                        "Auto send notification is disabled (ConfEnableAutoSendMSG = false). " +
                        "Skipping notification processing. Next check in {Interval} seconds.",
                        config.ConfTimeSendSec);
                    
                    // รอตาม interval แล้วข้ามไปรอบถัดไป (ไม่ query database, ไม่ส่งข้อความ)
                    await Task.Delay(TimeSpan.FromSeconds(config.ConfTimeSendSec), stoppingToken);
                    continue;
                }

                // ดึง status list จาก config (CSV string ? array)
                var statusList = config.ConfOutBoxStatus?.Split(',')
                    .Select(s => s.Trim())
                    .Where(s => !string.IsNullOrEmpty(s))
                    .ToArray()
                    ?? new[] { "NEW", "FAIL" };

                // ดึง pending notifications
                var notifications = await _repository.GetPendingNotificationsAsync(
                    statusList,
                    maxRetryCount: 3,
                    batchSize: 10,
                    cancellationToken: stoppingToken);

                // แปลงเป็น List เพื่อตรวจสอบว่ามีข้อมูลหรือไม่
                var notificationList = notifications.ToList();

                // เช็คว่ามีข้อมูลหรือไม่
                if (notificationList.Any())
                {
                    // มีข้อมูล ? ประมวลผลแต่ละ notification
                    foreach (var notification in notificationList)
                    {
                        if (stoppingToken.IsCancellationRequested)
                            break;

                        await ProcessNotificationAsync(notification, config, stoppingToken);
                    }

                    // Log เฉพาะเมื่อมีการประมวลผล
                    _logger.LogInformation(
                        "Processed {Count} notifications. Next cycle in {Interval} seconds.",
                        notificationList.Count, config.ConfTimeSendSec);
                }
                // ไม่มีข้อมูล ? ไม่ log, ไม่ทำอะไร (ข้ามไปรอบถัดไป)

                // รอตาม interval ที่กำหนด (เท่ากันทั้ง 2 กรณี)
                var interval = TimeSpan.FromSeconds(config.ConfTimeSendSec);
                await Task.Delay(interval, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("Service is stopping gracefully.");
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in LINE Notification Processor cycle.");
                await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
            }
        }

        _logger.LogInformation("LINE Notification Processor Service stopped.");
    }

    private async Task ProcessNotificationAsync(
        NotifyOutbox notification,
        LineNotificationSettings config,
        CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation(
                "Processing notification {NotifyId} (Type: {Type}, Retry: {Retry}/3)",
                notification.NotifyId, notification.NotifyType, notification.RetryCount);

            // =====================================
            // ตรวจสอบ notifyType เพื่อเลือก Flow
            // =====================================
            if (notification.NotifyType.Equals("TEXT", StringComparison.OrdinalIgnoreCase))
            {
                // TEXT-ONLY: ใช้ messageText, ข้าม Image update
                await ProcessTextOnlyNotificationAsync(notification, config, cancellationToken);
                return;
            }

            // =====================================
            // CAROUSEL/MULTIPLE Flow (เดิม)
            // =====================================

            // 1. อัพเดทสถานะเป็น SENDING (ทั้ง Outbox และ Image)
            await _repository.UpdateStatusToSendingAsync(notification.NotifyId, cancellationToken);
            await _repository.UpdateImageStatusToSendingAsync(notification.NotifyId, cancellationToken);

            // 2. Deserialize messagePayloadJSON
            if (string.IsNullOrEmpty(notification.MessagePayloadJson))
            {
                throw new InvalidOperationException("messagePayloadJSON is empty");
            }

            var payload = JsonSerializer.Deserialize<MessagePayload>(
                notification.MessagePayloadJson,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (payload?.Images == null || payload.Images.Count == 0)
            {
                throw new InvalidOperationException("No images found in payload");
            }

            // 3. สร้าง LineCarouselRequest
            var request = new LineCarouselRequest
            {
                GroupId = notification.TargetKey,  // LINE Group ID
                Msg = notification.MessageText ?? string.Empty,
                Images = payload.Images,
                SendType = notification.NotifyType.Equals("carousel", StringComparison.OrdinalIgnoreCase) 
                    ? "carousel" 
                    : "multiple"
            };

            // 4. เรียก LINE API
            var result = await SendToLineApiAsync(request, config, cancellationToken);

            // 5. อัพเดทสถานะตามผลลัพธ์
            if (result.Success)
            {
                var sentTime = DateTime.Now;

                // อัพเดท Outbox เป็น SUCCESS
                await _repository.UpdateStatusToSuccessAsync(
                    notification.NotifyId,
                    sentTime,
                    cancellationToken);

                // อัพเดท Image เป็น SUCCESS
                await _repository.UpdateImageStatusToSuccessAsync(
                    notification.NotifyId,
                    sentTime,
                    cancellationToken);

                _logger.LogInformation(
                    "Notification {NotifyId} sent successfully.",
                    notification.NotifyId);
            }
            else
            {
                throw new Exception(result.Message ?? "Unknown error");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Failed to process notification {NotifyId}. Retry: {Retry}/3",
                notification.NotifyId, notification.RetryCount + 1);

            // อัพเดท Outbox เป็น FAIL
            await _repository.UpdateStatusToFailAsync(
                notification.NotifyId,
                ex.Message,
                cancellationToken);

            // อัพเดท Image เป็น FAIL (เฉพาะกรณีไม่ใช่ TEXT)
            if (!notification.NotifyType.Equals("TEXT", StringComparison.OrdinalIgnoreCase))
            {
                await _repository.UpdateImageStatusToFailAsync(
                    notification.NotifyId,
                    ex.Message,
                    cancellationToken);
            }
        }
    }

    /// <summary>
    /// ประมวลผล Text-Only Notification
    /// ใช้ messageText จาก SYS_Notify_Outbox โดยตรง
    /// ไม่ต้องอัพเดท SYS_Notify_Outbox_Image
    /// </summary>
    private async Task ProcessTextOnlyNotificationAsync(
        NotifyOutbox notification,
        LineNotificationSettings config,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Processing TEXT-ONLY notification {NotifyId}",
            notification.NotifyId);

        // 1. อัพเดทสถานะเป็น SENDING (เฉพาะ Outbox)
        await _repository.UpdateStatusToSendingAsync(notification.NotifyId, cancellationToken);

        // 2. ตรวจสอบ messageText
        if (string.IsNullOrEmpty(notification.MessageText))
        {
            throw new InvalidOperationException("messageText is empty for TEXT notification");
        }

        // 3. สร้าง SendTextMessageRequest
        var request = new SendTextMessageRequest
        {
            GroupId = notification.TargetKey,  // LINE Group ID
            Message = notification.MessageText
        };

        // 4. เรียก LINE API (send-text)
        var result = await SendTextToLineApiAsync(request, config, cancellationToken);

        // 5. อัพเดทสถานะตามผลลัพธ์
        if (result.Success)
        {
            var sentTime = DateTime.Now;

            // อัพเดท Outbox เป็น SUCCESS (ไม่อัพเดท Image)
            await _repository.UpdateStatusToSuccessAsync(
                notification.NotifyId,
                sentTime,
                cancellationToken);

            _logger.LogInformation(
                "TEXT notification {NotifyId} sent successfully.",
                notification.NotifyId);
        }
        else
        {
            throw new Exception(result.Message ?? "Unknown error from send-text API");
        }
    }

    private async Task<ServiceResult<LineCarouselResponse>> SendToLineApiAsync(
        LineCarouselRequest request,
        LineNotificationSettings config,
        CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation(
                "Sending LINE notification: GroupId={GroupId}, ImageCount={ImageCount}, SendType={SendType}",
                request.GroupId, request.Images?.Count ?? 0, request.SendType);

            var client = _httpClientFactory.CreateClient("LineNotificationClient");
            
            // ? สร้าง HttpRequestMessage แทนการ add header ใน client
            var requestMessage = new HttpRequestMessage(HttpMethod.Post, "/api/v1/line-notification/send-carousel");
            
            // ? ใส่ Token Key สำหรับ authentication
            requestMessage.Headers.Add("X-API-Key", config.TokenKey);
            
            // ? Serialize request body
            requestMessage.Content = JsonContent.Create(request);

            _logger.LogInformation(
                "Calling LINE API endpoint: /api/v1/line-notification/send-carousel with TokenKey: {TokenKey}",
                config.TokenKey != null && config.TokenKey.Length > 20 
                    ? config.TokenKey.Substring(0, 20) + "..." 
                    : config.TokenKey ?? "NULL");

            var response = await client.SendAsync(requestMessage, cancellationToken);

            _logger.LogInformation(
                "LINE API response: StatusCode={StatusCode}",
                response.StatusCode);

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<ServiceResult<LineCarouselResponse>>(
                cancellationToken: cancellationToken);

            return result ?? new ServiceResult<LineCarouselResponse>
            {
                Success = false,
                Message = "Empty response from LINE API"
            };
        }
        catch (TaskCanceledException ex)
        {
            _logger.LogError(ex, 
                "LINE API request timeout. Request took longer than configured timeout.");
            
            return new ServiceResult<LineCarouselResponse>
            {
                Success = false,
                Message = $"Request timeout: {ex.Message}"
            };
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, 
                "HTTP request failed when calling LINE API.");

            return new ServiceResult<LineCarouselResponse>
            {
                Success = false,
                Message = $"HTTP request failed: {ex.Message}"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, 
                "Unexpected error when calling LINE API.");

            return new ServiceResult<LineCarouselResponse>
            {
                Success = false,
                Message = $"Unexpected error: {ex.Message}"
            };
        }
    }

    /// <summary>
    /// ส่งข้อความ Text-Only ไปยัง LINE API
    /// เรียก endpoint /api/v1/line-notification/send-text
    /// </summary>
    private async Task<ServiceResult<LineMessageResponse>> SendTextToLineApiAsync(
        SendTextMessageRequest request,
        LineNotificationSettings config,
        CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation(
                "Sending TEXT notification: GroupId={GroupId}, MessageLength={MessageLength}",
                request.GroupId, request.Message?.Length ?? 0);

            var client = _httpClientFactory.CreateClient("LineNotificationClient");

            var requestMessage = new HttpRequestMessage(HttpMethod.Post, "/api/v1/line-notification/send-text");
            requestMessage.Headers.Add("X-API-Key", config.TokenKey);
            requestMessage.Content = JsonContent.Create(request);

            _logger.LogInformation(
                "Calling LINE API endpoint: /api/v1/line-notification/send-text");

            var response = await client.SendAsync(requestMessage, cancellationToken);

            _logger.LogInformation(
                "LINE API (send-text) response: StatusCode={StatusCode}",
                response.StatusCode);

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<ServiceResult<LineMessageResponse>>(
                cancellationToken: cancellationToken);

            return result ?? new ServiceResult<LineMessageResponse>
            {
                Success = false,
                Message = "Empty response from LINE API (send-text)"
            };
        }
        catch (TaskCanceledException ex)
        {
            _logger.LogError(ex, 
                "LINE API (send-text) request timeout.");

            return new ServiceResult<LineMessageResponse>
            {
                Success = false,
                Message = $"Request timeout: {ex.Message}"
            };
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, 
                "HTTP request failed when calling LINE API (send-text).");

            return new ServiceResult<LineMessageResponse>
            {
                Success = false,
                Message = $"HTTP request failed: {ex.Message}"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, 
                "Unexpected error when calling LINE API (send-text).");

            return new ServiceResult<LineMessageResponse>
            {
                Success = false,
                Message = $"Unexpected error: {ex.Message}"
            };
        }
    }
}

/// <summary>
/// DTO สำหรับ deserialize messagePayloadJSON
/// </summary>
public class MessagePayload
{
    public List<ImageItem> Images { get; set; } = new();
}

using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using WMS.Business.Services.LineNotification.Interfaces;
using WMS.Framework.Interfaces.Notification;
using WMS.Model.DTOs.Notification;

namespace WMS.API.Controllers.LineNotification;

/// <summary>
/// API Controller สำหรับรับ Webhook จาก LINE
/// Phase 2: ใช้ INotifyConfigService เพื่อดึงค่า config จาก database
/// Phase 3: เพิ่ม GroupID Update feature (parse #UPD_ messages)
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/line-webhook")]
public class LineWebhookController : ControllerBase
{
    private readonly ILineNotificationService _lineService;
    private readonly INotifyConfigService _notifyConfigService;
    private readonly IMessageParserService _messageParser;
    private readonly INotifyTargetUpdateService _notifyTargetUpdateService;
    private readonly ILogger<LineWebhookController> _logger;

    /// <summary>
    /// Constructor - Inject dependencies
    /// Phase 3: เพิ่ม IMessageParserService และ INotifyTargetUpdateService
    /// </summary>
    /// <param name="lineService">LINE notification service</param>
    /// <param name="notifyConfigService">Service สำหรับดึง config จาก database</param>
    /// <param name="messageParser">Service สำหรับ parse update command</param>
    /// <param name="notifyTargetUpdateService">Service สำหรับ process GroupID update</param>
    /// <param name="logger">Logger instance</param>
    public LineWebhookController(
        ILineNotificationService lineService,
        INotifyConfigService notifyConfigService,
        IMessageParserService messageParser,
        INotifyTargetUpdateService notifyTargetUpdateService,
        ILogger<LineWebhookController> logger)
    {
        _lineService = lineService;
        _notifyConfigService = notifyConfigService;
        _messageParser = messageParser;
        _notifyTargetUpdateService = notifyTargetUpdateService;
        _logger = logger;
    }

    /// <summary>
    /// รับ Webhook callback จาก LINE
    /// Phase 2: ดึง ChannelSecret จาก database เพื่อ validate signature
    /// Phase 3: ตรวจจับและประมวลผล #UPD_ messages สำหรับ GroupID update
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>200 OK</returns>
    [HttpPost("callback")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Callback(CancellationToken cancellationToken = default)
    {
        // เพิ่ม: Log ทุกครั้งที่มี request เข้ามา
        _logger.LogInformation("=== LINE Webhook Request Received ===");
        _logger.LogInformation("Request Path: {Path}", Request.Path);
        _logger.LogInformation("Request Method: {Method}", Request.Method);
        _logger.LogInformation("Client IP: {ClientIP}", HttpContext.Connection.RemoteIpAddress);

        try
        {
            // === อ่าน Raw Request Body ก่อน Model Binding ===
            string requestBody;
            using (var reader = new StreamReader(
                Request.Body, 
                Encoding.UTF8, 
                detectEncodingFromByteOrderMarks: false,
                bufferSize: 1024,
                leaveOpen: false))
            {
                requestBody = await reader.ReadToEndAsync();
            }

            // เพิ่ม: Log request body (ตัดให้สั้นลง)
            var bodyPreview = requestBody.Length > 500 
                ? requestBody.Substring(0, 500) + "..." 
                : requestBody;
            _logger.LogInformation("Request Body Preview: {Body}", bodyPreview);

            // Deserialize manually
            LineWebhookRequest? request;
            try
            {
                request = System.Text.Json.JsonSerializer.Deserialize<LineWebhookRequest>(
                    requestBody,
                    new System.Text.Json.JsonSerializerOptions 
                    { 
                        PropertyNameCaseInsensitive = true 
                    });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to deserialize request body");
                return BadRequest("Invalid JSON format");
            }

            if (request == null || request.Events == null || request.Events.Count == 0)
            {
                _logger.LogWarning("Request is null or has no events");
                return Ok(new { status = "success", eventCount = 0 });
            }

            // ตรวจสอบ signature
            var signature = Request.Headers["X-Line-Signature"].FirstOrDefault();
            
            // เพิ่ม: Log signature (masked)
            var signatureMasked = string.IsNullOrEmpty(signature) 
                ? "NULL" 
                : signature.Substring(0, Math.Min(10, signature.Length)) + "...";
            _logger.LogInformation("X-Line-Signature (masked): {Signature}", signatureMasked);

            if (string.IsNullOrEmpty(signature))
            {
                _logger.LogWarning("Missing X-Line-Signature header");
                return Unauthorized("Missing signature");
            }

            // ดึง config จาก database (มี cache 60 นาที)
            var config = await _notifyConfigService.GetConfigAsync();
            
            // เพิ่ม: Log config status
            _logger.LogInformation("Config loaded: ChannelSecret={HasSecret}, ChannelAccessToken={HasToken}",
                !string.IsNullOrEmpty(config.ChannelSecret),
                !string.IsNullOrEmpty(config.ChannelAccessToken));

            // === DEBUG: Log Channel Secret และ Signature (masked) ===
            var channelSecretMasked = string.IsNullOrEmpty(config.ChannelSecret)
                ? "NULL"
                : $"{config.ChannelSecret.Substring(0, Math.Min(8, config.ChannelSecret.Length))}*** (Length: {config.ChannelSecret.Length})";
            
            var signatureFullMasked = string.IsNullOrEmpty(signature)
                ? "NULL"
                : $"{signature.Substring(0, Math.Min(15, signature.Length))}*** (Length: {signature.Length})";
            
            _logger.LogWarning(
                "DEBUG Signature Validation - ChannelSecret: {ChannelSecret}, Signature: {Signature}, BodyLength: {BodyLength}",
                channelSecretMasked,
                signatureFullMasked,
                requestBody.Length
            );
            // === END DEBUG ===

            var isValid = _lineService.ValidateSignature(
                config.ChannelSecret,
                requestBody,
                signature);

            if (!isValid)
            {
                _logger.LogWarning("Invalid LINE signature - Signature validation failed!");
                _logger.LogError("Request body (first 200 chars): {Body}", 
                    requestBody.Length > 200 ? requestBody.Substring(0, 200) : requestBody);
                return Unauthorized("Invalid signature");
            }

            _logger.LogInformation("? Signature validation SUCCESS");

            // Process events
            _logger.LogInformation("Received {EventCount} webhook events", request.Events.Count);

            foreach (var evt in request.Events)
            {
                _logger.LogInformation("Event type: {EventType}, Source: {SourceType}",
                    evt.Type, evt.Source.Type);

                // ========================================
                // Phase 3: GroupID Update Feature
                // ตรวจจับ #UPD_ messages จาก group
                // ========================================
                if (evt.Type == "message" && 
                    evt.Source.Type == "group" && 
                    evt.Message?.Type == "text" &&
                    !string.IsNullOrEmpty(evt.Source.GroupId))
                {
                    var messageText = evt.Message.Text ?? "";

                    // Log ข้อความที่ได้รับ
                    _logger.LogInformation(
                        "LINE group message detected. Group ID: {GroupId}, User ID: {UserId}, Message: {Message}",
                        evt.Source.GroupId, evt.Source.UserId, messageText);

                    // Parse เพื่อตรวจสอบว่าเป็น update command หรือไม่
                    var parseResult = _messageParser.ParseUpdateCommand(messageText);

                    if (parseResult.IsValid)
                    {
                        _logger.LogInformation(
                            "Detected update command for targetCode: {TargetCode} in group: {GroupId}",
                            parseResult.TargetCode, evt.Source.GroupId);

                        try
                        {
                            // ประมวลผล update request
                            var updateResult = await _notifyTargetUpdateService.ProcessUpdateAsync(
                                parseResult.TargetCode,
                                evt.Source.GroupId,
                                evt.Source.UserId ?? "",
                                evt.Message.Id ?? "",
                                evt.ReplyToken ?? ""
                            );

                            _logger.LogInformation(
                                "Update result for {TargetCode}: Success={Success}, Message={Message}",
                                parseResult.TargetCode,
                                updateResult.Success,
                                updateResult.Message);
                        }
                        catch (Exception updateEx)
                        {
                            _logger.LogError(updateEx,
                                "Exception while processing update for targetCode: {TargetCode}",
                                parseResult.TargetCode);
                            // ไม่ throw exception ออกไปเพราะต้องการให้ LINE ได้รับ 200 OK
                        }
                    }
                    else
                    {
                        // ไม่ใช่ update command, log แล้วดำเนินการต่อ
                        _logger.LogDebug(
                            "Message is not an update command: {Message}",
                            messageText);
                    }
                }
                // ========================================
                // Phase 2: Log other message events
                // ========================================
                else if (evt.Type == "message" && evt.Message?.Type == "text")
                {
                    _logger.LogInformation("Received text message: {Text}", evt.Message.Text);
                }
            }

            return Ok(new { status = "success", eventCount = request.Events.Count });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing webhook");
            // LINE expects 200 OK even on errors (to avoid retries)
            return Ok(new { status = "error", message = ex.Message });
        }
    }

    /// <summary>
    /// Health check endpoint
    /// </summary>
    [HttpGet("health")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult Health()
    {
        return Ok(new
        {
            status = "healthy",
            service = "LINE Webhook",
            timestamp = DateTime.UtcNow
        });
    }
}

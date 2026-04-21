using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using WMS.Framework.Common;
using WMS.Framework.Interfaces.Notification;
using WMS.Model.DTOs.Notification;

namespace WMS.API.Controllers.LineNotification;

/// <summary>
/// API Controller สำหรับส่งข้อความผ่าน LINE Messaging API
/// 
/// Authentication: ต้องส่ง Header 'X-API-Key' ที่ถูกต้องสำหรับทุก request
/// API Key สามารถดูได้จากตาราง SYS_NogifyConfig.confTokenKey
/// 
/// Example:
/// curl -X POST https://api.example.com/api/v1/line-notification/send-carousel \
///   -H "X-API-Key: YOUR_API_KEY_HERE" \
///   -H "Content-Type: application/json" \
///   -d '{"groupId": "...", "images": [...]}'
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/line-notification")]
public class LineNotificationController : ControllerBase
{
    private readonly ILineNotificationService _lineService;
    private readonly ILogger<LineNotificationController> _logger;

    public LineNotificationController(
        ILineNotificationService lineService,
        ILogger<LineNotificationController> logger)
    {
        _lineService = lineService;
        _logger = logger;
    }

    /// <summary>
    /// ส่งข้อความธรรมดาไปยัง LINE Group
    /// </summary>
    /// <param name="request">ข้อมูลการส่งข้อความ</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>ผลลัพธ์การส่งข้อความ</returns>
    [HttpPost("send-text")]
    [ProducesResponseType(typeof(LineMessageResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SendTextMessage(
        [FromBody] SendTextMessageRequest request,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("SendTextMessage called for group: {GroupId}", request.GroupId);

        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var result = await _lineService.SendTextMessageAsync(
            request.GroupId,
            request.Message,
            cancellationToken);

        if (result.Success)
        {
            return Ok(result);
        }

        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// ส่งข้อความพร้อมรูปภาพ (URL-based)
    /// </summary>
    /// <param name="request">ข้อมูลการส่งข้อความพร้อมรูปภาพ</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>ผลลัพธ์การส่งข้อความ</returns>
    [HttpPost("send-mixed")]
    [ProducesResponseType(typeof(LineMessageResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SendMixedMessage(
        [FromBody] SendMixedMessageRequest request,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("SendMixedMessage called for group: {GroupId} with {ImageCount} images",
            request.GroupId, request.Images.Count);

        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var result = await _lineService.SendMixedMessageAsync(
            request.GroupId,
            request.Message,
            request.Images,
            cancellationToken);

        if (result.Success)
        {
            return Ok(result);
        }

        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// ส่งข้อความพร้อมอัปโหลดรูปภาพจาก IFormFile
    /// (Phase 1.5 - Not yet implemented)
    /// </summary>
    /// <param name="groupId">LINE Group ID</param>
    /// <param name="message">ข้อความ (optional)</param>
    /// <param name="files">ไฟล์รูปภาพ</param>
    /// <param name="imageUrls">URLs ของรูปภาพ (optional)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>ผลลัพธ์การส่งข้อความ</returns>
    [HttpPost("send-with-files")]
    [ProducesResponseType(typeof(LineMessageResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status501NotImplemented)]
    public async Task<IActionResult> SendWithFiles(
        [FromForm] string groupId,
        [FromForm] string? message,
        [FromForm] List<IFormFile>? files,
        [FromForm] List<string>? imageUrls,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("SendWithFiles called for group: {GroupId}", groupId);

        if (string.IsNullOrEmpty(groupId))
        {
            return BadRequest("Group ID is required");
        }

        var result = await _lineService.SendImagesWithFilesAsync(
            groupId,
            message,
            files,
            imageUrls,
            cancellationToken);

        if (result.Success)
        {
            return Ok(result);
        }

        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// ส่งรูปภาพหลายรูปไปยัง LINE Group
    /// รองรับการแบ่งรูปอัตโนมัติและประหยัด Quota
    /// รองรับทั้ง Carousel และ Multiple Image modes
    /// Phase 4: เพิ่ม Image Validation ก่อนส่ง
    /// </summary>
    /// <param name="request">ข้อมูล Carousel request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>ผลลัพธ์การส่ง Carousel</returns>
    [HttpPost("send-carousel")]
    [ProducesResponseType(typeof(ServiceResult<LineCarouselResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SendCarousel(
        [FromBody] LineCarouselRequest request,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("SendCarousel called for group: {GroupId} with {ImageCount} images in {SendType} mode",
            request.GroupId, request.Images.Count, request.SendType);

        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        // =====================================
        // Phase 4: Image Validation (Parallel)
        // ตรวจสอบรูปภาพทั้งหมดพร้อมกัน (Timeout 5 วินาที)
        // =====================================
        var validationTasks = request.Images.Select(img => new
        {
            Url = img.ImgURL,
            Task = CheckImageExistsAsync(img.ImgURL, cancellationToken)
        }).ToList();

        await Task.WhenAll(validationTasks.Select(x => x.Task));

        var validImages = validationTasks
            .Where(x => x.Task.Result)
            .Select(x => x.Url)
            .ToList();

        var invalidImages = validationTasks
            .Where(x => !x.Task.Result)
            .Select(x => x.Url)
            .ToList();

        // Log ผลการตรวจสอบ
        if (invalidImages.Any())
        {
            _logger.LogWarning(
                "Found {InvalidCount}/{TotalCount} invalid images for group {GroupId}. Invalid URLs: {InvalidUrls}",
                invalidImages.Count, request.Images.Count, request.GroupId, string.Join(", ", invalidImages)
            );
        }

        // =====================================
        // ตัดสินใจว่าจะส่งอะไร
        // =====================================
        ServiceResult<LineCarouselResponse> result;

        if (validImages.Count > 0)
        {
            // มีรูปที่ valid ? ส่ง carousel/multiple
            _logger.LogInformation("Sending {SendType} with {ValidCount} valid images", 
                request.SendType, validImages.Count);
            
            // Phase 5: เปลี่ยนการส่ง parameter
            // กรองเฉพาะ ImageItem ที่มี valid URLs
            var validImageItems = request.Images
                .Where(img => validImages.Contains(img.ImgURL))
                .ToList();
            
            result = await _lineService.SendCarouselAsync(
                request.GroupId,
                request.Msg,
                validImageItems,  // ส่ง List<ImageItem> แทน List<string>
                request.SendType,
                cancellationToken);

            // เพิ่ม invalidImages list ใน response (ถ้ามี)
            if (result.Success && invalidImages.Any() && result.Data != null)
            {
                result.Data.InvalidImages = invalidImages;
                result.Message = $"{result.Message} (Sent {validImages.Count}/{request.Images.Count} images)";
            }
        }
        else if (!string.IsNullOrEmpty(request.Msg))
        {
            // ไม่มีรูปเลย แต่มีข้อความ ? Fallback เป็น text-only
            _logger.LogWarning(
                "No valid images found for group {GroupId}. Falling back to text-only message",
                request.GroupId
            );
            
            var textResult = await _lineService.SendTextMessageAsync(
                request.GroupId,
                request.Msg,
                cancellationToken
            );

            // แปลง LineMessageResponse ? LineCarouselResponse
            var messageResponse = textResult.Data as LineMessageResponse;
            
            result = new ServiceResult<LineCarouselResponse>
            {
                Success = textResult.Success,
                Message = "No valid images found. Sent text-only message instead.",
                StatusCode = textResult.StatusCode,
                Data = new LineCarouselResponse
                {
                    GroupId = request.GroupId,
                    MessageType = "Text",
                    TotalImages = 0,
                    CarouselCount = 0,
                    RequestCount = messageResponse?.MessageCount ?? 1,
                    QuotaUsed = messageResponse?.MessageCount ?? 1,
                    SentAt = DateTime.UtcNow,
                    InvalidImages = invalidImages
                }
            };
        }
        else
        {
            // ไม่มีทั้งรูปและข้อความ ? Error
            _logger.LogError("No valid images and no message to send for group {GroupId}", request.GroupId);
            
            return BadRequest(new
            {
                error = "No valid images found and no message provided",
                invalidImages = invalidImages
            });
        }

        if (result.Success)
        {
            return Ok(result);
        }

        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// ตรวจสอบว่า image URL สามารถเข้าถึงได้หรือไม่ (ใช้ HEAD request)
    /// Phase 4: Image Validation Helper
    /// Timeout: 5 วินาที
    /// </summary>
    /// <param name="imageUrl">URL ของรูปภาพ</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>true ถ้ารูปมีอยู่และเข้าถึงได้, false ถ้าไม่สามารถเข้าถึง</returns>
    private async Task<bool> CheckImageExistsAsync(string imageUrl, CancellationToken cancellationToken)
    {
        try
        {
            using var httpClient = new HttpClient 
            { 
                Timeout = TimeSpan.FromSeconds(5) 
            };
            
            var response = await httpClient.SendAsync(
                new HttpRequestMessage(HttpMethod.Head, imageUrl),
                HttpCompletionOption.ResponseHeadersRead,
                cancellationToken
            );
            
            return response.IsSuccessStatusCode;
        }
        catch (TaskCanceledException)
        {
            // Timeout ? ถือว่ารูปไม่ valid
            _logger.LogWarning("Image check timeout (5s): {ImageUrl}", imageUrl);
            return false;
        }
        catch (Exception ex)
        {
            // Error อื่นๆ ? ถือว่ารูปไม่ valid
            _logger.LogWarning(ex, "Failed to check image URL: {ImageUrl}", imageUrl);
            return false;
        }
    }
}

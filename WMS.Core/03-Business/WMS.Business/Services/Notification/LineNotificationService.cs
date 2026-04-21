using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Text;
using System.Text.Json;
using WMS.Business.Services.Base;
using WMS.Business.Services.LineNotification.Interfaces;
using WMS.Framework.Common;
using WMS.Framework.Interfaces.Notification;
using WMS.Model.DTOs.Config;
using WMS.Model.DTOs.Notification;

namespace WMS.Business.Services.Notification;

/// <summary>
/// Service สำหรับ LINE Notification
/// Phase 2: ใช้ Database แทน appsettings.json
/// ดึงข้อมูล configuration จาก INotifyConfigService
/// </summary>
public class LineNotificationService : BaseService<LineNotificationService>, ILineNotificationService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly INotifyConfigService _notifyConfigService;
    private const string LINE_API_URL = "https://api.line.me/v2/bot/message/push";
    
    // Image Carousel limits ตาม LINE API specification
    private const int MAX_IMAGES_PER_CAROUSEL = 10;
    private const int MAX_CAROUSELS_PER_REQUEST = 5;

    /// <summary>
    /// Constructor - Inject INotifyConfigService แทน IOptions
    /// </summary>
    /// <param name="httpClientFactory">HTTP client factory</param>
    /// <param name="notifyConfigService">Service สำหรับดึง config จาก database</param>
    /// <param name="logger">Logger instance</param>
    public LineNotificationService(
        IHttpClientFactory httpClientFactory,
        INotifyConfigService notifyConfigService,
        ILogger<LineNotificationService> logger)
        : base(logger)
    {
        _httpClientFactory = httpClientFactory;
        _notifyConfigService = notifyConfigService;
    }

    /// <summary>
    /// ส่งข้อความธรรมดา
    /// </summary>
    public async Task<ServiceResult<object>> SendTextMessageAsync(
        string groupId,
        string message,
        CancellationToken cancellationToken = default)
    {
        LogOperationStart("SendTextMessage", new { groupId, messageLength = message.Length });

        try
        {
            var payload = new
            {
                to = groupId,
                messages = new[]
                {
                    new { type = "text", text = message }
                }
            };

            var result = await SendToLineApiAsync(payload, cancellationToken);

            if (result.Success)
            {
                var response = new LineMessageResponse
                {
                    GroupId = groupId,
                    MessageType = "Text",
                    MessageCount = 1,
                    LineApiResponse = result.Data,
                    SentAt = DateTime.UtcNow
                };

                LogOperationSuccess("SendTextMessage", response);

                return ServiceResult<object>.SuccessResult(
                    response,
                    "Text message sent successfully");
            }

            return ServiceResult<object>.FailureResult(
                result.Message ?? "Failed to send message", result.StatusCode);
        }
        catch (Exception ex)
        {
            LogOperationError("SendTextMessage", ex);
            return ServiceResult<object>.FailureResult(
                $"Error sending text message: {ex.Message}", 500);
        }
    }

    /// <summary>
    /// ส่งข้อความพร้อมรูปภาพ
    /// </summary>
    public async Task<ServiceResult<object>> SendMixedMessageAsync(
        string groupId,
        string? message,
        object imagesObj,
        CancellationToken cancellationToken = default)
    {
        var images = imagesObj as List<LineImageMessage> ?? new List<LineImageMessage>();
        LogOperationStart("SendMixedMessage", new { groupId, imageCount = images.Count });

        try
        {
            var messages = new List<object>();

            // Add text message
            if (!string.IsNullOrWhiteSpace(message))
            {
                messages.Add(new { type = "text", text = message });
            }

            // Add images
            foreach (var image in images)
            {
                if (string.IsNullOrWhiteSpace(image.ImageUrl))
                {
                    _logger.LogWarning("Image URL is empty, skipping");
                    continue;
                }

                messages.Add(new
                {
                    type = "image",
                    originalContentUrl = image.ImageUrl,
                    previewImageUrl = image.PreviewImageUrl ?? image.ImageUrl
                });
            }

            if (messages.Count == 0)
            {
                return ServiceResult<object>.FailureResult(
                    "No valid messages to send", 400);
            }

            var payload = new { to = groupId, messages };
            var result = await SendToLineApiAsync(payload, cancellationToken);

            if (result.Success)
            {
                var response = new LineMessageResponse
                {
                    GroupId = groupId,
                    MessageType = "Mixed",
                    MessageCount = messages.Count,
                    LineApiResponse = result.Data,
                    SentAt = DateTime.UtcNow
                };

                LogOperationSuccess("SendMixedMessage", response);

                return ServiceResult<object>.SuccessResult(
                    response,
                    "Mixed message sent successfully");
            }

            return ServiceResult<object>.FailureResult(
                result.Message ?? "Failed to send message", result.StatusCode);
        }
        catch (Exception ex)
        {
            LogOperationError("SendMixedMessage", ex);
            return ServiceResult<object>.FailureResult(
                $"Error sending mixed message: {ex.Message}", 500);
        }
    }

    /// <summary>
    /// ส่งข้อความพร้อม Upload รูปภาพ (Phase 1.5 - TODO)
    /// </summary>
    public async Task<ServiceResult<object>> SendImagesWithFilesAsync(
        string groupId,
        string? message,
        object? filesObj,
        object? imageUrlsObj,
        CancellationToken cancellationToken = default)
    {
        var files = filesObj as List<IFormFile>;
        LogOperationStart("SendImagesWithFiles", new { groupId, fileCount = files?.Count ?? 0 });

        await Task.CompletedTask;

        _logger.LogWarning("SendImagesWithFilesนยังไม่ได้ implement (Phase 1.5)");

        return ServiceResult<object>.FailureResult(
            "SendImagesWithFiles not yet implemented", 501);
    }

    /// <summary>
    /// ส่ง Carousels (แบบเก่า)
    /// </summary>
    public async Task<ServiceResult<object>> SendCarouselsAsync(
        string groupId,
        List<CarouselColumn> columns,
        CancellationToken cancellationToken = default)
    {
        LogOperationStart("SendCarousels", new { groupId, carouselCount = columns.Count });

        try
        {
            if (columns == null || columns.Count == 0)
            {
                return ServiceResult<object>.FailureResult(
                    "No carousel columns provided", 400);
            }

            if (columns.Count > MAX_CAROUSELS_PER_REQUEST)
            {
                return ServiceResult<object>.FailureResult(
                    $"A maximum of {MAX_CAROUSELS_PER_REQUEST} carousels can be sent at once", 400);
            }

            var messages = new List<object>();
            foreach (var column in columns)
            {
                var carouselMessage = new
                {
                    type = "template",
                    altText = column.Title ?? "Carousel",
                    template = new
                    {
                        type = "carousel",
                        columns = new[] { new
                            {
                                thumbnailImageUrl = column.ThumbnailImageUrl,
                                imageBackgroundColor = "#FFFFFF",
                                title = column.Title,
                                text = column.Text,
                                defaultAction = new
                                {
                                    type = "uri",
                                    uri = column.DefaultActionUri
                                },
                                actions = column.Actions?.Select(a => new
                                {
                                    type = a.Type.ToString().ToLower(),
                                    label = a.Label,
                                    uri = a.Uri,
                                    data = a.Data
                                }).ToArray()
                            }
                        }
                    }
                };

                messages.Add(carouselMessage);
            }

            var payload = new { to = groupId, messages };
            var result = await SendToLineApiAsync(payload, cancellationToken);

            if (result.Success)
            {
                var response = new LineMessageResponse
                {
                    GroupId = groupId,
                    MessageType = "Carousel",
                    MessageCount = messages.Count,
                    LineApiResponse = result.Data,
                    SentAt = DateTime.UtcNow
                };

                LogOperationSuccess("SendCarousels", response);

                return ServiceResult<object>.SuccessResult(
                    response,
                    "Carousels sent successfully");
            }

            return ServiceResult<object>.FailureResult(
                result.Message ?? "Failed to send carousels", result.StatusCode);
        }
        catch (Exception ex)
        {
            LogOperationError("SendCarousels", ex);
            return ServiceResult<object>.FailureResult(
                $"Error sending carousels: {ex.Message}", 500);
        }
    }

    /// <summary>
    /// ตรวจสอบ LINE Signature
    /// </summary>
    public bool ValidateSignature(string channelSecret, string requestBody, string signature)
    {
        return WMS.Framework.Helpers.LineSignatureValidator.Validate(
            channelSecret, requestBody, signature);
    }

    // ========================================
    // GroupID Update Feature Methods
    // ========================================

    /// <summary>
    /// Unsend (delete) a message from LINE chat
    /// ?????ข?????????????? (????? secret command)
    /// </summary>
    /// <remarks>
    /// LINE API: DELETE https://api.line.me/v2/bot/message/{messageId}
    /// ???: ????????????? (LINE API ??????????? message ?????????)
    /// </remarks>
    public async Task<bool> UnsendMessageAsync(
        string messageId,
        CancellationToken cancellationToken = default)
    {
        LogOperationStart("UnsendMessage", new { messageId });

        try
        {
            // ?? config ?? database
            var config = await _notifyConfigService.GetConfigAsync();

            var httpClient = _httpClientFactory.CreateClient("LineApiClient");
            httpClient.DefaultRequestHeaders.Clear();
            httpClient.DefaultRequestHeaders.Add("Authorization",
                $"Bearer {config.ChannelAccessToken}");

            var unsendUrl = $"https://api.line.me/v2/bot/message/{messageId}";

            _logger.LogInformation("Calling LINE Unsend API for messageId: {MessageId}", messageId);

            var response = await httpClient.DeleteAsync(unsendUrl, cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                _logger.LogInformation("Successfully unsent message: {MessageId}", messageId);
                return true;
            }
            else
            {
                var errorBody = await response.Content.ReadAsStringAsync(cancellationToken);
                _logger.LogWarning(
                    "Failed to unsend message: {MessageId}. Status: {StatusCode}, Response: {Response}",
                    messageId, response.StatusCode, errorBody);
                return false;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Exception while unsending message: {MessageId}", messageId);
            return false;
        }
    }

    /// <summary>
    /// Send reply message using replyToken
    /// ?????????????????? LINE webhook event
    /// </summary>
    /// <remarks>
    /// LINE API: POST https://api.line.me/v2/bot/message/reply
    /// Reply token ?????????????? LINE ?????? 1 ????
    /// </remarks>
    public async Task<bool> SendReplyMessageAsync(
        string replyToken,
        string messageText,
        CancellationToken cancellationToken = default)
    {
        LogOperationStart("SendReplyMessage", new { replyToken, messageLength = messageText.Length });

        try
        {
            // ?? config ?? database
            var config = await _notifyConfigService.GetConfigAsync();

            var httpClient = _httpClientFactory.CreateClient("LineApiClient");
            httpClient.DefaultRequestHeaders.Clear();
            httpClient.DefaultRequestHeaders.Add("Authorization",
                $"Bearer {config.ChannelAccessToken}");

            var replyUrl = "https://api.line.me/v2/bot/message/reply";

            var payload = new
            {
                replyToken = replyToken,
                messages = new[]
                {
                    new { type = "text", text = messageText }
                }
            };

            var jsonPayload = JsonSerializer.Serialize(payload, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

            _logger.LogInformation("Calling LINE Reply API with replyToken: {ReplyToken}", replyToken);

            var response = await httpClient.PostAsync(replyUrl, content, cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                _logger.LogInformation("Successfully sent reply message");
                return true;
            }
            else
            {
                var errorBody = await response.Content.ReadAsStringAsync(cancellationToken);
                _logger.LogWarning(
                    "Failed to send reply message. Status: {StatusCode}, Response: {Response}",
                    response.StatusCode, errorBody);
                return false;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Exception while sending reply message");
            return false;
        }
    }

    // ======================================
    // Image Carousel Methods (New Feature)
    // ======================================

    /// <summary>
    /// ส่ง Image Carousel (หลายรูป) ไปยัง LINE
    /// รองรับการแบ่งรูปอัตโนมัติ และประหยัด Quota
    /// </summary>
    public async Task<ServiceResult<WMS.Framework.Common.LineCarouselResponse>> SendCarouselAsync(
        string groupId,
        string altText,
        List<string> imageUrls,
        CancellationToken cancellationToken = default)
    {
        LogOperationStart("SendCarousel", new { groupId, imageCount = imageUrls.Count });

        try
        {
            // Validate input
            if (imageUrls == null || imageUrls.Count == 0)
            {
                return ServiceResult<WMS.Framework.Common.LineCarouselResponse>.FailureResult(
                    "No images provided", 400);
            }

            var totalImages = imageUrls.Count;
            _logger.LogInformation($"Processing {totalImages} images for carousel");

            // Step 1: แปลง HTTP URLs เป็น HTTPS proxy URLs
            var proxyUrls = await ConvertToProxyUrlsAsync(imageUrls);

            // Step 2: แบ่งรูปเป็น chunks ละ 10 รูป (Carousel limit)
            var imageChunks = SplitIntoChunks(proxyUrls, MAX_IMAGES_PER_CAROUSEL);
            var carouselCount = imageChunks.Count;

            _logger.LogInformation($"Split into {carouselCount} carousels");

            // Step 3: สร้าง messages (ข้อความ + Carousel)
            var allMessages = new List<object>();

            // เพิ่มข้อความข้อความก่อน (ถ้ามี)
            if (!string.IsNullOrWhiteSpace(altText))
            {
                allMessages.Add(new
                {
                    type = "text",
                    text = altText
                });
            }

            // สร้าง Carousel messages
            var carouselMessages = CreateCarouselMessages(imageChunks, altText);
            allMessages.AddRange(carouselMessages);

            // Step 4: แบ่ง messages เป็น groups (max 5 messages per request)
            var messageGroups = SplitIntoChunks(allMessages, MAX_CAROUSELS_PER_REQUEST);
            var requestCount = messageGroups.Count;

            _logger.LogInformation($"Will send {requestCount} request(s) to LINE");

            // Step 5: ส่งไปยัง LINE API
            var allSuccess = true;
            var errorMessage = string.Empty;

            foreach (var messageGroup in messageGroups)
            {
                var payload = new { to = groupId, messages = messageGroup };
                var result = await SendToLineApiAsync(payload, cancellationToken);

                if (!result.Success)
                {
                    allSuccess = false;
                    errorMessage = result.Message ?? "Failed to send carousel";
                    _logger.LogError($"Failed to send message group: {errorMessage}");
                    break;
                }

                // Delay เล็กน้อยระหว่าง request เพื่อหลีก rate limiting
                if (requestCount > 1)
                {
                    await Task.Delay(500, cancellationToken);
                }
            }

            if (!allSuccess)
            {
                return ServiceResult<WMS.Framework.Common.LineCarouselResponse>.FailureResult(
                    errorMessage, 500);
            }

            var response = new WMS.Framework.Common.LineCarouselResponse
            {
                GroupId = groupId,
                MessageType = "Carousel",
                TotalImages = totalImages,
                CarouselCount = carouselCount,
                RequestCount = requestCount,
                QuotaUsed = requestCount,
                SentAt = DateTime.UtcNow
            };

            LogOperationSuccess("SendCarousel", response);

            return ServiceResult<WMS.Framework.Common.LineCarouselResponse>.SuccessResult(
                response,
                "ส่ง Image Carousel สำเร็จ");
        }
        catch (Exception ex)
        {
            LogOperationError("SendCarousel", ex);
            return ServiceResult<WMS.Framework.Common.LineCarouselResponse>.FailureResult(
                $"Error sending carousel: {ex.Message}", 500);
        }
    }

    /// <summary>
    /// ส่งรูปภาพหลายรูปไปยัง LINE
    /// รองรับทั้ง Carousel และ Multiple Image modes
    /// Phase 5: รองรับ Flex Bubble Carousel
    /// Phase 5.1: แก้ไข altText ให้มีค่า default เสมอ
    /// </summary>
    public async Task<ServiceResult<WMS.Framework.Common.LineCarouselResponse>> SendCarouselAsync(
        string groupId,
        string? altText,
        List<ImageItem> imageItems,
        string sendType = "carousel",
        CancellationToken cancellationToken = default)
    {
        LogOperationStart("SendCarousel", new { groupId, imageCount = imageItems.Count, sendType });

        try
        {
            // Validate input
            if (imageItems == null || imageItems.Count == 0)
            {
                return ServiceResult<WMS.Framework.Common.LineCarouselResponse>.FailureResult(
                    "No images provided", 400);
            }

            // Validate sendType
            if (sendType != "carousel" && sendType != "multiple")
            {
                return ServiceResult<WMS.Framework.Common.LineCarouselResponse>.FailureResult(
                    "sendType must be 'carousel' or 'multiple'", 400);
            }

            // ? Phase 5.1: ให้แน่ใจว่า altText ไม่เป็น null/empty
            // ถ้าไม่มีข้อความ ให้ใช้ default altText สำหรับ Flex Message
            var messageAltText = string.IsNullOrWhiteSpace(altText) 
                ? "Image Gallery" 
                : altText;

            // Extract URLs สำหรับ validation และ proxy conversion
            var imageUrls = imageItems.Select(x => x.ImgURL).ToList();
            var totalImages = imageUrls.Count;
            
            _logger.LogInformation($"Processing {totalImages} images in '{sendType}' mode");

            // Step 1: แปลง HTTP URLs เป็น HTTPS proxy URLs
            var proxyUrls = await ConvertToProxyUrlsAsync(imageUrls);

            // Step 2: สร้าง messages ตาม sendType
            List<object> imageMessages;
            int carouselCount = 0;

            if (sendType == "carousel")
            {
                // ? Carousel mode: ใช้ messageAltText ที่มี default แล้ว
                var imageChunks = SplitIntoChunks(proxyUrls, MAX_IMAGES_PER_CAROUSEL);
                carouselCount = imageChunks.Count;
                imageMessages = CreateFlexBubbleCarousel(imageChunks, imageItems, messageAltText);
                _logger.LogInformation($"Created {carouselCount} Flex Bubble carousels");
            }
            else // sendType == "multiple"
            {
                // Multiple mode: ส่งรูปเป็น message แยกกัน
                imageMessages = CreateMultipleImageMessages(proxyUrls);
                _logger.LogInformation($"Created {imageMessages.Count} individual image messages");
            }

            // Step 3: เพิ่มข้อความข้านหน้า (เฉพาะถ้ามี altText จริงๆ)
            var allMessages = new List<object>();

            // ? เช็คจาก altText เดิม ไม่ใช่ messageAltText
            if (!string.IsNullOrWhiteSpace(altText))
            {
                allMessages.Add(new
                {
                    type = "text",
                    text = altText
                });
            }

            allMessages.AddRange(imageMessages);

            // Step 4: แบ่ง messages เป็น groups (max 5 messages per request)
            var messageGroups = SplitIntoChunks(allMessages, MAX_CAROUSELS_PER_REQUEST);
            var requestCount = messageGroups.Count;

            _logger.LogInformation($"Will send {requestCount} request(s) to LINE");

            // Step 5: ส่งไปยัง LINE API
            var allSuccess = true;
            var errorMessage = string.Empty;

            foreach (var messageGroup in messageGroups)
            {
                var payload = new { to = groupId, messages = messageGroup };
                var result = await SendToLineApiAsync(payload, cancellationToken);

                if (!result.Success)
                {
                    allSuccess = false;
                    errorMessage = result.Message ?? "Failed to send messages";
                    _logger.LogError($"Failed to send message group: {errorMessage}");
                    break;
                }

                // Delay เล็กน้อยระหว่าง request เพื่อหลีกเลี่ยง rate limiting
                if (requestCount > 1)
                {
                    await Task.Delay(500, cancellationToken);
                }
            }

            if (!allSuccess)
            {
                return ServiceResult<WMS.Framework.Common.LineCarouselResponse>.FailureResult(
                    errorMessage, 500);
            }

            var response = new WMS.Framework.Common.LineCarouselResponse
            {
                GroupId = groupId,
                MessageType = sendType == "carousel" ? "FlexBubbleCarousel" : "Multiple",
                TotalImages = totalImages,
                CarouselCount = carouselCount,
                RequestCount = requestCount,
                QuotaUsed = requestCount,
                SentAt = DateTime.UtcNow
            };

            LogOperationSuccess("SendCarousel", response);

            return ServiceResult<WMS.Framework.Common.LineCarouselResponse>.SuccessResult(
                response,
                $"ส่ง {response.MessageType} Images สำเร็จ");
        }
        catch (Exception ex)
        {
            LogOperationError("SendCarousel", ex);
            return ServiceResult<WMS.Framework.Common.LineCarouselResponse>.FailureResult(
                $"Error sending images: {ex.Message}", 500);
        }
    }

    /// <summary>
    /// สร้าง Flex Message Bubble Carousel
    /// รองรับ dynamic content และ URI action
    /// Phase 5: ใหม่
    /// Phase 5.1: altText จะไม่เป็น null แล้ว (มี default ใน SendCarouselAsync)
    /// </summary>
    private List<object> CreateFlexBubbleCarousel(
        List<List<string>> imageChunks,
        List<ImageItem> imageItems,
        string altText)  // ? เปลี่ยนเป็น non-nullable เพราะมี default แล้ว
    {
        try
        {
            var messages = new List<object>();
            var imageIndex = 0;

            foreach (var chunk in imageChunks)
            {
                var bubbles = new List<object>();

                foreach (var imageUrl in chunk)
                {
                    if (imageIndex >= imageItems.Count)
                        break;

                    var item = imageItems[imageIndex];

                    // สร้าง bubble แต่ละอัน
                    var bubble = CreateFlexBubble(imageUrl, item);
                    bubbles.Add(bubble);

                    imageIndex++;
                }

                // สร้าง Flex Carousel Message
                var flexMessage = new
                {
                    type = "flex",
                    altText = altText,  // ? ใช้ altText ที่มี default แล้วจาก SendCarouselAsync
                    contents = new
                    {
                        type = "carousel",
                        contents = bubbles
                    }
                };

                messages.Add(flexMessage);
            }

            return messages;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating Flex Bubble carousel");
            throw;
        }
    }

    /// <summary>
    /// สร้าง Flex Bubble แต่ละอัน
    /// Phase 5: ใหม่
    /// </summary>
    private object CreateFlexBubble(string imageUrl, ImageItem item)
    {
        try
        {
            // สร้าง body contents (แสดงเฉพาะ field ที่มีข้อมูล)
            var bodyContents = new List<object>();

            // Title
            if (!string.IsNullOrEmpty(item.Title))
            {
                bodyContents.Add(new
                {
                    type = "text",
                    text = item.Title,
                    weight = "bold",
                    size = "sm",
                    wrap = true
                });
            }

            // CustomerName (Phase 6: เพิ่มใหม่ - แสดงต่อจาก Title)
            if (!string.IsNullOrEmpty(item.CustomerName))
            {
                bodyContents.Add(new
                {
                    type = "box",
                    layout = "vertical",
                    contents = new[]
                    {
                        new
                        {
                            type = "text",
                            text = item.CustomerName,
                            size = "xs",
                            color = "#8c8c8c",
                            margin = "md",
                            flex = 0
                        }
                    }
                });
            }

            // Code
            if (!string.IsNullOrEmpty(item.Code))
            {
                bodyContents.Add(new
                {
                    type = "box",
                    layout = "vertical",
                    contents = new[]
                    {
                        new
                        {
                            type = "text",
                            text = item.Code,
                            size = "xs",
                            color = "#8c8c8c",
                            margin = "md",
                            flex = 0
                        }
                    }
                });
            }

            // Description
            if (!string.IsNullOrEmpty(item.Description))
            {
                bodyContents.Add(new
                {
                    type = "box",
                    layout = "vertical",
                    contents = new[]
                    {
                        new
                        {
                            type = "box",
                            layout = "baseline",
                            spacing = "sm",
                            contents = new[]
                            {
                                new
                                {
                                    type = "text",
                                    text = item.Description,
                                    wrap = true,
                                    color = "#8c8c8c",
                                    size = "xs",
                                    flex = 5
                                }
                            }
                        }
                    }
                });
            }

            // สร้าง bubble object
            var bubble = new Dictionary<string, object>
            {
                { "type", "bubble" },
                { "size", "micro" },
                { "hero", new
                    {
                        type = "image",
                        url = imageUrl,
                        size = "full",
                        aspectMode = "cover",
                        aspectRatio = "320:213",
                        action = new
                        {
                            type = "uri",
                            uri = imageUrl  // คลิกแล้วเปิดรูปใหญ่
                        }
                    }
                }
            };

            // เพิ่ม body เฉพาะตอนที่มีข้อมูล
            if (bodyContents.Count > 0)
            {
                bubble.Add("body", new
                {
                    type = "box",
                    layout = "vertical",
                    contents = bodyContents,
                    spacing = "sm",
                    paddingAll = "13px"
                });
            }

            return bubble;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating Flex Bubble");
            throw;
        }
    }

    /// <summary>
    /// แปลง HTTP URLs เป็น HTTPS proxy URLs
    /// Phase 2: ดึงค่า ImageProxyBaseUrl จาก database แทน config
    /// </summary>
    private async Task<List<string>> ConvertToProxyUrlsAsync(List<string> imageUrls)
    {
        try
        {
            // ดึง config จาก database
            var config = await _notifyConfigService.GetConfigAsync();
            var imageProxyBaseUrl = config.ImageProxyBaseUrl;

            if (string.IsNullOrEmpty(imageProxyBaseUrl))
            {
                // Fallback to PublicBaseUrl + /api/v1/imageproxy
                imageProxyBaseUrl = $"{config.ImgPublicBaseUrl}/api/v1/imageproxy";
            }

            return imageUrls.Select(url =>
            {
                try
                {
                    // ถ้าเป็น HTTPS อยู่แล้ว ใช้ตรง ๆ
                    if (url.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                    {
                        return url;
                    }

                    // แปลง HTTP เป็น HTTPS ผ่าน proxy
                    var encodedUrl = Uri.EscapeDataString(url);
                    return $"{imageProxyBaseUrl}?url={encodedUrl}";
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to convert URL: {Url}", url);
                    return url; // Return original URL if conversion fails
                }
            }).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in ConvertToProxyUrls");
            return imageUrls; // Return original list if conversion fails
        }
    }

    /// <summary>
    /// แบ่ง List เป็น chunks ตามขนาดที่กำหนด
    /// </summary>
    private List<List<T>> SplitIntoChunks<T>(List<T> items, int chunkSize)
    {
        try
        {
            var chunks = new List<List<T>>();

            for (int i = 0; i < items.Count; i += chunkSize)
            {
                chunks.Add(items.Skip(i).Take(chunkSize).ToList());
            }

            return chunks;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error splitting into chunks");
            throw;
        }
    }

    /// <summary>
    /// สร้าง Carousel message objects
    /// </summary>
    private List<object> CreateCarouselMessages(List<List<string>> imageChunks, string altText)
    {
        try
        {
            var messages = new List<object>();
            var imageIndex = 1;

            foreach (var chunk in imageChunks)
            {
                var columns = chunk.Select(url => new
                {
                    imageUrl = url,
                    action = new
                    {
                        type = "message",
                        label = $"รูปที่ {imageIndex}",
                        text = $"เลือกรูปที่ {imageIndex++}"
                    }
                }).ToArray();

                var carousel = new
                {
                    type = "template",
                    altText = altText,
                    template = new
                    {
                        type = "image_carousel",
                        columns = columns
                    }
                };

                messages.Add(carousel);
            }

            return messages;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating carousel messages");
            throw;
        }
    }

    /// <summary>
    /// สร้าง Multiple Image Messages (ส่งรูปเป็น message แยกกัน)
    /// ใช้สำหรับแสดงรูปขนาดใหญ่เต็มจอ
    /// </summary>
    private List<object> CreateMultipleImageMessages(List<string> imageUrls)
    {
        try
        {
            var messages = new List<object>();

            foreach (var url in imageUrls)
            {
                messages.Add(new
                {
                    type = "image",
                    originalContentUrl = url,
                    previewImageUrl = url
                });
            }

            return messages;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating multiple image messages");
            throw;
        }
    }

    // ======================================
    // Private Helper Methods
    // ======================================

    /// <summary>
    /// ส่งข้อความไปยัง LINE API
    /// Phase 2: ดึง ChannelAccessToken จาก database แทน config
    /// </summary>
    private async Task<ServiceResult<string>> SendToLineApiAsync(
        object payload,
        CancellationToken cancellationToken)
    {
        try
        {
            // ดึง config จาก database (มี cache 60 นาที)
            var config = await _notifyConfigService.GetConfigAsync();

            var httpClient = _httpClientFactory.CreateClient("LineApiClient");
            httpClient.DefaultRequestHeaders.Clear();
            httpClient.DefaultRequestHeaders.Add("Authorization",
                $"Bearer {config.ChannelAccessToken}");

            var jsonPayload = JsonSerializer.Serialize(payload, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

            _logger.LogDebug("Sending to LINE API: {Url}", LINE_API_URL);
            _logger.LogDebug("Payload: {Payload}", jsonPayload);

            var response = await httpClient.PostAsync(LINE_API_URL, content, cancellationToken);
            var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                _logger.LogInformation("LINE API response: {Response}", responseBody);
                return ServiceResult<string>.SuccessResult(responseBody, "Success");
            }
            else
            {
                _logger.LogError("LINE API error: {StatusCode} - {Response}",
                    response.StatusCode, responseBody);
                return ServiceResult<string>.FailureResult(
                    $"LINE API error: {responseBody}", (int)response.StatusCode);
            }
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "HTTP request exception calling LINE API");
            return ServiceResult<string>.FailureResult(
                $"Network error: {ex.Message}", 503);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Exception calling LINE API");
            return ServiceResult<string>.FailureResult(ex.Message, 500);
        }
    }
}

// ======================================
// Supporting Classes
// ======================================

public class CarouselColumn
{
    public string? Title { get; set; }
    public string? Text { get; set; }
    public string? ThumbnailImageUrl { get; set; }
    public string? DefaultActionUri { get; set; }
    public List<CarouselAction>? Actions { get; set; }
}

public class CarouselAction
{
    public ActionType Type { get; set; }
    public string Label { get; set; } = string.Empty;
    public string? Uri { get; set; }
    public string? Data { get; set; }
}

public enum ActionType
{
    URL,
    Postback,
    MessengerEcho
}

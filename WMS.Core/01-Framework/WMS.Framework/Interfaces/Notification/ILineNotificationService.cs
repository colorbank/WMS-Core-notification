using WMS.Framework.Common;

namespace WMS.Framework.Interfaces.Notification;

/// <summary>
/// Interface สำหรับ LINE Notification Service
/// กำหนด contract สำหรับการส่งข้อความและรูปภาพผ่าน LINE Messaging API
/// </summary>
public interface ILineNotificationService
{
    /// <summary>
    /// ส่งข้อความธรรมดาไปยัง LINE Group
    /// </summary>
    Task<ServiceResult<object>> SendTextMessageAsync(
        string groupId,
        string message,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// ส่งข้อความพร้อมรูปภาพ (URL-based)
    /// </summary>
    Task<ServiceResult<object>> SendMixedMessageAsync(
        string groupId,
        string? message,
        object images,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// ส่งข้อความพร้อมอัปโหลดรูปภาพจาก files (Phase 1.5 - Not yet implemented)
    /// </summary>
    Task<ServiceResult<object>> SendImagesWithFilesAsync(
        string groupId,
        string? message,
        object? files,
        object? imageUrls,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// ส่งรูปภาพหลายรูปไปยัง LINE
    /// รองรับทั้ง Carousel และ Multiple Image modes
    /// Phase 5: เปลี่ยนเป็นรับ List<ImageItem> แทน List<string>
    /// </summary>
    Task<ServiceResult<LineCarouselResponse>> SendCarouselAsync(
        string groupId,
        string? altText,
        List<ImageItem> imageItems,
        string sendType = "carousel",
        CancellationToken cancellationToken = default);

    /// <summary>
    /// ตรวจสอบ LINE webhook signature
    /// </summary>
    bool ValidateSignature(string channelSecret, string requestBody, string signature);

    // ========================================
    // Added for GroupID Update Feature
    // ========================================
    
    /// <summary>
    /// Unsend (delete) a message from LINE chat
    /// ใช้สำหรับลบข้อความออกจากแชท (สำหรับ secret command)
    /// </summary>
    Task<bool> UnsendMessageAsync(
        string messageId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Send reply message using replyToken
    /// ใช้สำหรับส่งข้อความตอบกลับผ่าน LINE webhook event
    /// </summary>
    Task<bool> SendReplyMessageAsync(
        string replyToken,
        string messageText,
        CancellationToken cancellationToken = default);
}

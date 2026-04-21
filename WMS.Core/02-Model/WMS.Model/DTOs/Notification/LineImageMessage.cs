namespace WMS.Model.DTOs.Notification;

/// <summary>
/// DTO สำหรับรูปภาพที่จะส่งผ่าน LINE
/// </summary>
public class LineImageMessage
{
    /// <summary>
    /// URL ของรูปต้นฉบับ (HTTPS required, max 10MB)
    /// </summary>
    public string ImageUrl { get; set; } = string.Empty;

    /// <summary>
    /// URL ของรูป preview (HTTPS required, max 1MB)
    /// ถ้าไม่ระบุจะใช้ ImageUrl
    /// </summary>
    public string? PreviewImageUrl { get; set; }
}

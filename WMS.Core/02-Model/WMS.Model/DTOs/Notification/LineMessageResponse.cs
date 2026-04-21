namespace WMS.Model.DTOs.Notification;

/// <summary>
/// Response DTO สำหรับผลลัพธ์การส่งข้อความ LINE
/// </summary>
public class LineMessageResponse
{
    /// <summary>
    /// LINE Group ID หรือ User ID ที่ส่งไป
    /// </summary>
    public string GroupId { get; set; } = string.Empty;

    /// <summary>
    /// ประเภทข้อความ (Text, Image, Mixed)
    /// </summary>
    public string MessageType { get; set; } = string.Empty;

    /// <summary>
    /// จำนวนข้อความที่ส่ง
    /// </summary>
    public int MessageCount { get; set; }

    /// <summary>
    /// Response จาก LINE API (JSON string)
    /// </summary>
    public string? LineApiResponse { get; set; }

    /// <summary>
    /// เวลาที่ส่ง
    /// </summary>
    public DateTime SentAt { get; set; }

    /// <summary>
    /// ข้อความ error (ถ้ามี)
    /// </summary>
    public string? ErrorMessage { get; set; }
}

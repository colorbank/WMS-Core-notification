using System.ComponentModel.DataAnnotations;

namespace WMS.Model.DTOs.Notification;

/// <summary>
/// Request DTO สำหรับส่งข้อความพร้อมรูปภาพ
/// </summary>
public class SendMixedMessageRequest
{
    /// <summary>
    /// LINE Group ID หรือ User ID
    /// </summary>
    [Required(ErrorMessage = "Group ID is required")]
    public string GroupId { get; set; } = string.Empty;

    /// <summary>
    /// ข้อความที่ต้องการส่ง (optional)
    /// </summary>
    [StringLength(5000, ErrorMessage = "Message cannot exceed 5000 characters")]
    public string? Message { get; set; }

    /// <summary>
    /// รายการรูปภาพ (URLs)
    /// </summary>
    [Required(ErrorMessage = "At least one image is required")]
    [MinLength(1, ErrorMessage = "At least one image is required")]
    public List<LineImageMessage> Images { get; set; } = new();
}

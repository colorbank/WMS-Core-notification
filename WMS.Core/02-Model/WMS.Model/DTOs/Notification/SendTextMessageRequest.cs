using System.ComponentModel.DataAnnotations;

namespace WMS.Model.DTOs.Notification;

/// <summary>
/// Request DTO สำหรับส่งข้อความธรรมดา
/// </summary>
public class SendTextMessageRequest
{
    /// <summary>
    /// LINE Group ID หรือ User ID
    /// </summary>
    [Required(ErrorMessage = "Group ID is required")]
    public string GroupId { get; set; } = string.Empty;

    /// <summary>
    /// ข้อความที่ต้องการส่ง
    /// </summary>
    [Required(ErrorMessage = "Message is required")]
    [StringLength(5000, ErrorMessage = "Message cannot exceed 5000 characters")]
    public string Message { get; set; } = string.Empty;
}

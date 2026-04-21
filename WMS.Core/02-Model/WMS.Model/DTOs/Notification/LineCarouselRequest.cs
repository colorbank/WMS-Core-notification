using System.ComponentModel.DataAnnotations;
using WMS.Framework.Common;

namespace WMS.Model.DTOs.Notification;

/// <summary>
/// Request model สำหรับส่ง Image Messages ผ่าน LINE
/// รองรับทั้ง Carousel และ Multiple Image modes
/// </summary>
public class LineCarouselRequest
{
    /// <summary>
    /// ข้อความที่จะแสดง (optional - ถ้าไม่ใส่จะส่งแค่รูป)
    /// </summary>
    [StringLength(400, ErrorMessage = "msg cannot exceed 400 characters")]
    public string? Msg { get; set; }

    /// <summary>
    /// LINE User ID, Group ID หรือ Room ID
    /// Format: U/C/R + 32 hex characters
    /// </summary>
    [Required(ErrorMessage = "groupId is required")]
    [RegularExpression(@"^[UCR][0-9a-f]{32}$", 
        ErrorMessage = "Invalid LINE User/Group/Room ID format")]
    public string GroupId { get; set; } = string.Empty;

    /// <summary>
    /// ประเภทการส่ง: "carousel" (default) หรือ "multiple"
    /// </summary>
    [RegularExpression(@"^(carousel|multiple)$", 
        ErrorMessage = "sendType must be 'carousel' or 'multiple'")]
    public string SendType { get; set; } = "carousel";

    /// <summary>
    /// รายการรูปภาพที่จะส่ง
    /// </summary>
    [Required(ErrorMessage = "images is required")]
    [MinLength(1, ErrorMessage = "At least 1 image is required")]
    [MaxLength(100, ErrorMessage = "Maximum 100 images allowed")]
    public List<ImageItem> Images { get; set; } = new();
}

using System.ComponentModel.DataAnnotations;

namespace WMS.Framework.Common;

/// <summary>
/// รูปภาพพร้อมข้อมูลสำหรับ LINE Flex Bubble Carousel
/// Phase 5: ย้ายมาจาก WMS.Model เพื่อหลีกเลี่ยง circular dependency
/// </summary>
public class ImageItem
{
    /// <summary>
    /// URL ของรูปภาพ (ต้องเป็น HTTP หรือ HTTPS)
    /// </summary>
    [Required(ErrorMessage = "imgURL is required")]
    [Url(ErrorMessage = "imgURL must be a valid URL")]
    public string ImgURL { get; set; } = string.Empty;

    /// <summary>
    /// หัวข้อที่แสดงใน Bubble (optional)
    /// </summary>
    [StringLength(50, ErrorMessage = "Title cannot exceed 50 characters")]
    public string? Title { get; set; }

    /// <summary>
    /// ชื่อลูกค้าที่แสดงใน Bubble (optional)
    /// Phase 6: เพิ่มใหม่สำหรับแสดงชื่อลูกค้า
    /// </summary>
    [StringLength(100, ErrorMessage = "CustomerName cannot exceed 100 characters")]
    public string? CustomerName { get; set; }

    /// <summary>
    /// รหัสที่แสดงใน Bubble (optional)
    /// </summary>
    [StringLength(30, ErrorMessage = "Code cannot exceed 30 characters")]
    public string? Code { get; set; }

    /// <summary>
    /// รายละเอียดที่แสดงใน Bubble (optional)
    /// </summary>
    [StringLength(100, ErrorMessage = "Description cannot exceed 100 characters")]
    public string? Description { get; set; }
}

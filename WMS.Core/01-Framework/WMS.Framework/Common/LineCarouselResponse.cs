namespace WMS.Framework.Common;

/// <summary>
/// Response model สำหรับ Carousel ที่ส่งสำเร็จ
/// อยู่ใน Framework layer เพื่อหลีกเลี่ยง circular dependency
/// </summary>
public class LineCarouselResponse
{
    /// <summary>
    /// LINE Group/User ID ที่ส่งไป
    /// </summary>
    public string GroupId { get; set; } = string.Empty;

    /// <summary>
    /// ประเภทข้อความ (ควรเป็น "Carousel")
    /// </summary>
    public string MessageType { get; set; } = "Carousel";

    /// <summary>
    /// จำนวนรูปภาพทั้งหมด
    /// </summary>
    public int TotalImages { get; set; }

    /// <summary>
    /// จำนวน Carousel ที่สร้าง (แต่ละ Carousel มีได้สูงสุด 10 รูป)
    /// </summary>
    public int CarouselCount { get; set; }

    /// <summary>
    /// จำนวน Request ที่ส่งไปยัง LINE API (แต่ละ Request มีได้สูงสุด 5 Carousel)
    /// </summary>
    public int RequestCount { get; set; }

    /// <summary>
    /// Quota ที่ใช้ไป (เท่ากับ RequestCount)
    /// </summary>
    public int QuotaUsed { get; set; }

    /// <summary>
    /// เวลาที่ส่ง
    /// </summary>
    public DateTime SentAt { get; set; }

    /// <summary>
    /// Response จาก LINE API (optional)
    /// </summary>
    public object? LineApiResponse { get; set; }

    /// <summary>
    /// รายการ Image URLs ที่ไม่สามารถเข้าถึงได้ (Phase 4: Image Validation)
    /// null หรือ empty list ถ้ารูปทุกตัว valid
    /// </summary>
    public List<string>? InvalidImages { get; set; }
}

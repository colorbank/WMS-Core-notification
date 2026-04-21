namespace WMS.Model.DTOs.Notification;

/// <summary>
/// DTO สำหรับข้อมูลจากตาราง SYS_NotifyTarget
/// ใช้สำหรับ query และ mapping ข้อมูล
/// </summary>
public class NotifyTargetDto
{
    /// <summary>
    /// Primary Key ของตาราง SYS_NotifyTarget
    /// </summary>
    public int NotifyTargetID { get; set; }

    /// <summary>
    /// รหัส Target (Unique Identifier)
    /// Example: "CUST001_LINE_TRACE_MAIN", "SUP001_LINE_MAIN"
    /// </summary>
    public string TargetCode { get; set; } = string.Empty;

    /// <summary>
    /// ชื่อแสดงของ Target (ภาษาไทย)
    /// Example: "LINE กลุ่มหลักสอบกลับ ลูกค้า CUST001"
    /// </summary>
    public string DisplayName { get; set; } = string.Empty;

    /// <summary>
    /// ประเภทของ Target
    /// Values: "LINE_GROUP", "EMAIL_TO", "WEBHOOK_POST"
    /// </summary>
    public string TargetType { get; set; } = string.Empty;

    /// <summary>
    /// Key สำหรับ Target (LINE Group ID สำหรับ LINE_GROUP type)
    /// Example: "Udxxxxxxxxxxxxxxx1"
    /// </summary>
    public string? TargetKey { get; set; }

    /// <summary>
    /// ระบุว่า Target นี้เปิดใช้งานหรือไม่
    /// </summary>
    public bool IsEnabled { get; set; }

    /// <summary>
    /// ระบุว่า Target นี้ถูกลบหรือไม่ (Soft Delete)
    /// </summary>
    public bool IsDeleted { get; set; }
}

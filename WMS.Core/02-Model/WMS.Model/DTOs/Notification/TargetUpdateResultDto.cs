namespace WMS.Model.DTOs.Notification;

/// <summary>
/// DTO สำหรับผลลัพธ์การอัพเดท targetKey ใน SYS_NotifyTarget
/// </summary>
public class TargetUpdateResultDto
{
    /// <summary>
    /// ระบุว่าการอัพเดทสำเร็จหรือไม่
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// Target Code ที่ทำการอัพเดท
    /// Example: "CUST001_LINE_TRACE_MAIN"
    /// </summary>
    public string TargetCode { get; set; } = string.Empty;

    /// <summary>
    /// ข้อความแสดงผลลัพธ์ (สำหรับส่งกลับไปยัง LINE)
    /// Example: "? อัพเดท Group ID สำเร็จสำหรับ CUST001_LINE_TRACE_MAIN"
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// ระบุว่าเป็นการอัพเดทซ้ำหรือไม่ (targetKey มีค่าอยู่แล้ว)
    /// </summary>
    public bool IsDuplicate { get; set; }

    /// <summary>
    /// targetKey เดิมก่อนอัพเดท (ถ้ามี)
    /// </summary>
    public string? PreviousTargetKey { get; set; }
}

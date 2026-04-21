namespace WMS.Model.DTOs.Notification;

/// <summary>
/// DTO สำหรับผลลัพธ์การ parse ข้อความ update command
/// ใช้สำหรับ parse format: #UPD_TARGETCODE
/// </summary>
public class ParseResultDto
{
    /// <summary>
    /// ระบุว่า format ของข้อความถูกต้องหรือไม่
    /// </summary>
    public bool IsValid { get; set; }

    /// <summary>
    /// Target Code ที่ extract ได้จากข้อความ
    /// Example: "CUST001_LINE_TRACE_MAIN"
    /// </summary>
    public string TargetCode { get; set; } = string.Empty;

    /// <summary>
    /// ข้อความ error (ถ้า IsValid = false)
    /// </summary>
    public string? ErrorMessage { get; set; }
}

using WMS.Model.DTOs.Notification;

namespace WMS.Business.Services.LineNotification.Interfaces;

/// <summary>
/// Interface สำหรับ service ที่ parse ข้อความ update command จาก LINE
/// </summary>
public interface IMessageParserService
{
    /// <summary>
    /// Parse ข้อความเพื่อตรวจสอบว่าเป็น update command หรือไม่
    /// </summary>
    /// <param name="messageText">ข้อความจาก LINE (เช่น "#UPD_CUST001_LINE_TRACE_MAIN")</param>
    /// <returns>ผลลัพธ์การ parse พร้อม targetCode (ถ้า valid)</returns>
    /// <remarks>
    /// Format: #UPD_{TARGETCODE}
    /// - TARGETCODE ต้องเป็น uppercase A-Z, 0-9, และ _ เท่านั้น
    /// - Regex: ^#UPD_([A-Z0-9_]+)$
    /// 
    /// ตัวอย่าง:
    /// - "#UPD_CUST001_LINE_TRACE_MAIN" ? Valid, TargetCode = "CUST001_LINE_TRACE_MAIN"
    /// - "#upd_cust001_line_trace_main" ? Invalid (lowercase)
    /// - "UPD_CUST001_LINE_TRACE_MAIN" ? Invalid (missing #)
    /// - "#UPD_" ? Invalid (no targetCode)
    /// </remarks>
    ParseResultDto ParseUpdateCommand(string messageText);
}

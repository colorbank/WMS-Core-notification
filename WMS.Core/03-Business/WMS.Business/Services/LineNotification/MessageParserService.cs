using System.Text.RegularExpressions;
using WMS.Business.Services.LineNotification.Interfaces;
using WMS.Model.DTOs.Notification;

namespace WMS.Business.Services.LineNotification;

/// <summary>
/// Service สำหรับ parse ข้อความ update command จาก LINE
/// ใช้ Regex เพื่อตรวจสอบ format และ extract targetCode
/// </summary>
public class MessageParserService : IMessageParserService
{
    /// <summary>
    /// Regex pattern สำหรับ update command
    /// Format: #UPD_{TARGETCODE}
    /// - ต้องขึ้นต้นด้วย #UPD_
    /// - ตามด้วย TARGETCODE (uppercase A-Z, 0-9, underscore เท่านั้น)
    /// - ไม่มีอักขระอื่นต่อท้าย
    /// 
    /// Examples:
    /// - "#UPD_CUST001_LINE_TRACE_MAIN" ? Match
    /// - "#UPD_SUP001_LINE_MAIN" ? Match
    /// - "#upd_cust001" ? Not Match (lowercase)
    /// - "UPD_CUST001" ? Not Match (missing #)
    /// </summary>
    private const string UpdateCommandPattern = @"^#UPD_([A-Z0-9_]+)$";

    /// <summary>
    /// Parse ข้อความเพื่อตรวจสอบว่าเป็น update command หรือไม่
    /// </summary>
    public ParseResultDto ParseUpdateCommand(string messageText)
    {
        // ตรวจสอบ null/empty
        if (string.IsNullOrWhiteSpace(messageText))
        {
            return new ParseResultDto
            {
                IsValid = false,
                ErrorMessage = "Message text is empty"
            };
        }

        // Trim whitespace และ match pattern
        var match = Regex.Match(messageText.Trim(), UpdateCommandPattern);

        if (!match.Success)
        {
            return new ParseResultDto
            {
                IsValid = false,
                ErrorMessage = "Invalid format. Expected: #UPD_TARGETCODE (uppercase letters, numbers, and underscores only)"
            };
        }

        // Extract targetCode จาก capture group
        var targetCode = match.Groups[1].Value;

        return new ParseResultDto
        {
            IsValid = true,
            TargetCode = targetCode,
            ErrorMessage = null
        };
    }
}

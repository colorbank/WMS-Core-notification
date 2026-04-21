using WMS.Model.DTOs.Notification;

namespace WMS.Business.Services.LineNotification.Interfaces;

/// <summary>
/// Interface สำหรับ service ที่จัดการการอัพเดท targetKey ใน SYS_NotifyTarget
/// รวมถึงการ unsend message และส่งข้อความยืนยันผ่าน LINE
/// </summary>
public interface INotifyTargetUpdateService
{
    /// <summary>
    /// ประมวลผลการอัพเดท targetKey จาก LINE webhook event
    /// </summary>
    /// <param name="targetCode">รหัส Target ที่ต้องการอัพเดท (เช่น "CUST001_LINE_TRACE_MAIN")</param>
    /// <param name="groupId">LINE Group ID ใหม่</param>
    /// <param name="userId">LINE User ID ของผู้ส่งข้อความ</param>
    /// <param name="messageId">LINE Message ID (สำหรับ unsend)</param>
    /// <param name="replyToken">LINE Reply Token (สำหรับส่งข้อความตอบกลับ)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>ผลลัพธ์การอัพเดท</returns>
    /// <remarks>
    /// Flow:
    /// 1. ตรวจสอบว่า targetCode มีอยู่ใน SYS_NotifyTarget หรือไม่
    /// 2. ถ้าไม่มี ? Unsend message + ส่ง error message + return failure
    /// 3. ตรวจสอบว่ามี targetKey เดิมอยู่แล้วหรือไม่ (duplicate check)
    /// 4. Update targetKey ในฐานข้อมูล (overwrite ถ้า duplicate)
    /// 5. Unsend secret message
    /// 6. ส่งข้อความยืนยัน (พร้อมระบุว่า duplicate หรือไม่)
    /// 7. Log ผลลัพธ์ทั้งหมดด้วย ILogger
    /// </remarks>
    Task<TargetUpdateResultDto> ProcessUpdateAsync(
        string targetCode,
        string groupId,
        string userId,
        string messageId,
        string replyToken,
        CancellationToken cancellationToken = default);
}

using WMS.Model.DTOs.Notification;

namespace WMS.Business.Repositories.LineNotification.Interfaces;

/// <summary>
/// Interface สำหรับ Repository ของตาราง SYS_NotifyTarget
/// ใช้สำหรับ query และ update targetKey (LINE Group ID)
/// </summary>
public interface INotifyTargetRepository
{
    /// <summary>
    /// ค้นหา Target จาก targetCode
    /// </summary>
    /// <param name="targetCode">รหัส Target (เช่น "CUST001_LINE_TRACE_MAIN")</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>ข้อมูล Target หรือ null ถ้าไม่พบ</returns>
    Task<NotifyTargetDto?> GetByTargetCodeAsync(
        string targetCode,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// อัพเดท targetKey (LINE Group ID) ของ Target
    /// </summary>
    /// <param name="targetCode">รหัส Target</param>
    /// <param name="groupId">LINE Group ID ใหม่</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>true ถ้าอัพเดทสำเร็จ, false ถ้าไม่มี record ที่ update</returns>
    /// <remarks>
    /// - จะ update เฉพาะ record ที่ targetType = 'LINE_GROUP' AND isEnabled = 1 AND isDeleted = 0
    /// - จะ set update_by = 'admin', update_ip = 'DB', update_date = GETDATE()
    /// </remarks>
    Task<bool> UpdateTargetKeyAsync(
        string targetCode,
        string groupId,
        CancellationToken cancellationToken = default);
}

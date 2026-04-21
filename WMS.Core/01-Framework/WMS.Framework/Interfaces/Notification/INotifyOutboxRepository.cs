using WMS.Framework.Models.Notification;

namespace WMS.Framework.Interfaces.Notification;

/// <summary>
/// Repository Interface สำหรับจัดการ Notification Outbox
/// รองรับ Background Service ในการส่ง LINE Notification แบบ Queue-based
/// </summary>
public interface INotifyOutboxRepository
{
    /// <summary>
    /// ดึงรายการ Notification ที่รอส่ง (Status: NEW/FAIL, RetryCount < 3)
    /// ใช้ UPDLOCK และ READPAST เพื่อป้องกัน race condition
    /// </summary>
    /// <param name="statusList">สถานะที่ต้องการดึง (จาก NotifyConfig.ConfOutBoxStatus)</param>
    /// <param name="maxRetryCount">จำนวน retry สูงสุด (default: 3)</param>
    /// <param name="batchSize">จำนวน record ต่อ 1 batch (default: 10)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>รายการ Notification ที่รอส่ง</returns>
    Task<IEnumerable<NotifyOutbox>> GetPendingNotificationsAsync(
        string[] statusList,
        int maxRetryCount = 3,
        int batchSize = 10,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// อัปเดตสถานะเป็น SENDING (ก่อนส่ง)
    /// </summary>
    /// <param name="notifyId">Notification ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task UpdateStatusToSendingAsync(
        long notifyId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// อัปเดตสถานะเป็น SUCCESS (หลังส่งสำเร็จ)
    /// </summary>
    /// <param name="notifyId">Notification ID</param>
    /// <param name="sentTime">เวลาที่ส่งสำเร็จ</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task UpdateStatusToSuccessAsync(
        long notifyId,
        DateTime sentTime,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// อัปเดตสถานะเป็น FAIL (หลังส่งไม่สำเร็จ)
    /// เพิ่ม retryCount และบันทึก error message
    /// </summary>
    /// <param name="notifyId">Notification ID</param>
    /// <param name="errorMessage">ข้อความ error</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task UpdateStatusToFailAsync(
        long notifyId,
        string errorMessage,
        CancellationToken cancellationToken = default);

    #region SYS_Notify_Outbox_Image Methods

    /// <summary>
    /// อัพเดทสถานะรูปภาพเป็น SENDING (Batch by notifyID)
    /// อัพเดททุกรูปที่ผูกกับ notifyID ในคราวเดียว
    /// </summary>
    /// <param name="notifyId">Notification ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task UpdateImageStatusToSendingAsync(
        long notifyId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// อัพเดทสถานะรูปภาพเป็น SUCCESS (Batch by notifyID)
    /// อัพเดททุกรูปที่ผูกกับ notifyID ในคราวเดียว
    /// </summary>
    /// <param name="notifyId">Notification ID</param>
    /// <param name="sentTime">เวลาที่ส่งสำเร็จ</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task UpdateImageStatusToSuccessAsync(
        long notifyId,
        DateTime sentTime,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// อัพเดทสถานะรูปภาพเป็น FAIL (Batch by notifyID)
    /// อัพเดททุกรูปที่ผูกกับ notifyID ในคราวเดียว
    /// </summary>
    /// <param name="notifyId">Notification ID</param>
    /// <param name="errorMessage">ข้อความ error</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task UpdateImageStatusToFailAsync(
        long notifyId,
        string errorMessage,
        CancellationToken cancellationToken = default);

    #endregion
}

using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using WMS.Framework.Interfaces.Notification;
using WMS.Framework.Models.Notification;
using WMS.Framework.Data.Interfaces;

namespace WMS.Business.Repositories.Notification;

/// <summary>
/// Repository Implementation สำหรับจัดการ Notification Outbox
/// ใช้ Dapper ORM กับ SQL Server
/// ใช้ IDbConnectionFactory แทนการ inject IConfiguration โดยตรง
/// </summary>
public class NotifyOutboxRepository : INotifyOutboxRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public NotifyOutboxRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
    }

    public async Task<IEnumerable<NotifyOutbox>> GetPendingNotificationsAsync(
        string[] statusList,
        int maxRetryCount = 3,
        int batchSize = 10,
        CancellationToken cancellationToken = default)
    {
        // สร้าง IN clause แบบ dynamic
        var statusClause = string.Join(",", statusList.Select(s => $"'{s.Trim()}'"));

        var sql = $@"
            SELECT TOP (@BatchSize)
                o.notifyID,
                o.moduleID,
                o.templateID,
                o.refDocID,
                o.refDetailID,
                o.customerID,
                o.supplierID,
                o.[userID],
                o.notifyTargetID,
                o.notifyType,
                o.messageText,
                o.messagePayloadJSON,
                o.[status],
                o.retryCount,
                o.lastErrorMessage,
                o.scheduleTime,
                o.sentTime,
                o.lastTriedTime,
                o.isEnabled,
                o.isDeleted,
                nt.targetKey,
                nt.targetCode,
                nt.displayName,
                nt.targetType,
                t.templateCode,
                t.templateNameTH,
                t.templateNameEN
            FROM dbo.SYS_Notify_Outbox AS o WITH (UPDLOCK, READPAST)
            INNER JOIN dbo.SYS_NotifyTarget AS nt
                ON o.notifyTargetID = nt.notifyTargetID
            LEFT OUTER JOIN dbo.SYS_Notify_Template AS t
                ON o.templateID = t.templateID
            WHERE
                o.isDeleted = 0
                AND o.isEnabled = 1
                AND o.[status] IN({statusClause})
                AND o.retryCount < @MaxRetryCount
                AND o.scheduleTime <= GETDATE()
            ORDER BY o.scheduleTime ASC";

        // ? ใช้ IDbConnectionFactory แทน SqlConnection โดยตรง
        return await _connectionFactory.QueryAsync<NotifyOutbox>(
            sql,
            new { BatchSize = batchSize, MaxRetryCount = maxRetryCount });
    }

    public async Task UpdateStatusToSendingAsync(
        long notifyId,
        CancellationToken cancellationToken = default)
    {
        var sql = @"
            UPDATE dbo.SYS_Notify_Outbox
            SET 
                [status] = 'SENDING',
                lastTriedTime = GETDATE(),
                update_date = GETDATE(),
                update_by = 'System',
                update_ip = 'BackgroundService'
            WHERE notifyID = @NotifyId";

        await _connectionFactory.ExecuteAsync(sql, new { NotifyId = notifyId });
    }

    public async Task UpdateStatusToSuccessAsync(
        long notifyId,
        DateTime sentTime,
        CancellationToken cancellationToken = default)
    {
        var sql = @"
            UPDATE dbo.SYS_Notify_Outbox
            SET 
                [status] = 'SUCCESS',
                sentTime = @SentTime,
                lastTriedTime = GETDATE(),
                update_date = GETDATE(),
                update_by = 'System',
                update_ip = 'BackgroundService'
            WHERE notifyID = @NotifyId";

        await _connectionFactory.ExecuteAsync(sql, new { NotifyId = notifyId, SentTime = sentTime });
    }

    public async Task UpdateStatusToFailAsync(
        long notifyId,
        string errorMessage,
        CancellationToken cancellationToken = default)
    {
        var sql = @"
            UPDATE dbo.SYS_Notify_Outbox
            SET 
                -- ถ้า retry ยังไม่ถึง 3 ครั้ง ให้กลับเป็น NEW เพื่อลองใหม่
                -- ถ้า retry ครบ 3 ครั้งแล้ว ให้เป็น FAIL
                [status] = CASE 
                    WHEN retryCount + 1 >= 3 THEN 'FAIL' 
                    ELSE 'NEW'  -- เปลี่ยนจาก [status] เป็น 'NEW'
                END,
                retryCount = retryCount + 1,
                lastErrorMessage = @ErrorMessage,
                lastTriedTime = GETDATE(),
                update_date = GETDATE(),
                update_by = 'System',
                update_ip = 'BackgroundService'
            WHERE notifyID = @NotifyId";

        await _connectionFactory.ExecuteAsync(sql, new { NotifyId = notifyId, ErrorMessage = errorMessage });
    }

    #region SYS_Notify_Outbox_Image Methods

    /// <summary>
    /// อัพเดทสถานะรูปภาพเป็น SENDING (Batch by notifyID)
    /// </summary>
    public async Task UpdateImageStatusToSendingAsync(
        long notifyId,
        CancellationToken cancellationToken = default)
    {
        var sql = @"
            UPDATE dbo.SYS_Notify_Outbox_Image
            SET 
                sendStatus = 'SENDING',
                lastTriedTime = GETDATE(),
                update_date = GETDATE(),
                update_by = 'System',
                update_ip = 'BackgroundService'
            WHERE notifyID = @NotifyId
              AND isDeleted = 0
              AND isEnabled = 1";

        await _connectionFactory.ExecuteAsync(sql, new { NotifyId = notifyId });
    }

    /// <summary>
    /// อัพเดทสถานะรูปภาพเป็น SUCCESS (Batch by notifyID)
    /// </summary>
    public async Task UpdateImageStatusToSuccessAsync(
        long notifyId,
        DateTime sentTime,
        CancellationToken cancellationToken = default)
    {
        var sql = @"
            UPDATE dbo.SYS_Notify_Outbox_Image
            SET 
                sendStatus = 'SUCCESS',
                sentTime = @SentTime,
                lastTriedTime = GETDATE(),
                update_date = GETDATE(),
                update_by = 'System',
                update_ip = 'BackgroundService'
            WHERE notifyID = @NotifyId
              AND isDeleted = 0
              AND isEnabled = 1";

        await _connectionFactory.ExecuteAsync(sql, new { NotifyId = notifyId, SentTime = sentTime });
    }

    /// <summary>
    /// อัพเดทสถานะรูปภาพเป็น FAIL (Batch by notifyID)
    /// </summary>
    public async Task UpdateImageStatusToFailAsync(
        long notifyId,
        string errorMessage,
        CancellationToken cancellationToken = default)
    {
        var sql = @"
            UPDATE dbo.SYS_Notify_Outbox_Image
            SET 
                sendStatus = 'FAIL',
                lastErrorMessage = @ErrorMessage,
                lastTriedTime = GETDATE(),
                update_date = GETDATE(),
                update_by = 'System',
                update_ip = 'BackgroundService'
            WHERE notifyID = @NotifyId
              AND isDeleted = 0
              AND isEnabled = 1";

        await _connectionFactory.ExecuteAsync(sql, new { NotifyId = notifyId, ErrorMessage = errorMessage });
    }

    #endregion
}

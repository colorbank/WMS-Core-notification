using Dapper;
using Microsoft.Extensions.Logging;
using WMS.Business.Repositories.LineNotification.Interfaces;
using WMS.Framework.Data.Interfaces;
using WMS.Model.DTOs.Notification;

namespace WMS.Business.Repositories.LineNotification;

/// <summary>
/// Repository สำหรับจัดการข้อมูลตาราง SYS_NotifyTarget
/// ใช้ Dapper ORM และ IDbConnectionFactory pattern (เหมือน NotifyConfigService)
/// </summary>
public class NotifyTargetRepository : INotifyTargetRepository
{
    private readonly IDbConnectionFactory _connectionFactory;
    private readonly ILogger<NotifyTargetRepository> _logger;

    public NotifyTargetRepository(
        IDbConnectionFactory connectionFactory,
        ILogger<NotifyTargetRepository> logger)
    {
        _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// ค้นหา Target จาก targetCode
    /// WHERE conditions:
    /// - targetCode = @TargetCode
    /// - targetType = 'LINE_GROUP'
    /// - isEnabled = 1
    /// - isDeleted = 0
    /// </summary>
    public async Task<NotifyTargetDto?> GetByTargetCodeAsync(
        string targetCode,
        CancellationToken cancellationToken = default)
    {
        const string sql = @"
            SELECT 
                notifyTargetID AS NotifyTargetID,
                targetCode AS TargetCode,
                displayName AS DisplayName,
                targetType AS TargetType,
                targetKey AS TargetKey,
                isEnabled AS IsEnabled,
                isDeleted AS IsDeleted
            FROM SYS_NotifyTarget
            WHERE targetCode = @TargetCode
              AND targetType = 'LINE_GROUP'
              AND isEnabled = 1
              AND isDeleted = 0";

        try
        {
            _logger.LogInformation(
                "Querying SYS_NotifyTarget for targetCode: {TargetCode}",
                targetCode);

            var result = await _connectionFactory.QueryFirstOrDefaultAsync<NotifyTargetDto>(
                sql,
                new { TargetCode = targetCode }
            );

            if (result == null)
            {
                _logger.LogWarning(
                    "No target found for targetCode: {TargetCode} (targetType='LINE_GROUP', isEnabled=1, isDeleted=0)",
                    targetCode);
            }
            else
            {
                _logger.LogInformation(
                    "Target found: ID={NotifyTargetID}, Code={TargetCode}, HasTargetKey={HasKey}",
                    result.NotifyTargetID,
                    result.TargetCode,
                    !string.IsNullOrEmpty(result.TargetKey));
            }

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Error querying SYS_NotifyTarget for targetCode: {TargetCode}",
                targetCode);
            throw;
        }
    }

    /// <summary>
    /// อัพเดท targetKey (LINE Group ID)
    /// Fixed audit values:
    /// - update_by = 'admin'
    /// - update_ip = 'DB'
    /// - update_date = GETDATE()
    /// </summary>
    public async Task<bool> UpdateTargetKeyAsync(
        string targetCode,
        string groupId,
        CancellationToken cancellationToken = default)
    {
        const string sql = @"
            UPDATE SYS_NotifyTarget
            SET 
                targetKey = @GroupId,
                update_date = GETDATE(),
                update_by = 'admin',
                update_ip = 'DB'
            WHERE targetCode = @TargetCode
              AND targetType = 'LINE_GROUP'
              AND isEnabled = 1
              AND isDeleted = 0";

        try
        {
            _logger.LogInformation(
                "Updating targetKey for targetCode: {TargetCode} to groupId: {GroupId}",
                targetCode,
                groupId);

            var rowsAffected = await _connectionFactory.ExecuteAsync(sql, new
            {
                TargetCode = targetCode,
                GroupId = groupId
            });

            if (rowsAffected > 0)
            {
                _logger.LogInformation(
                    "Successfully updated targetKey for {TargetCode}. Rows affected: {RowsAffected}",
                    targetCode,
                    rowsAffected);
                return true;
            }
            else
            {
                _logger.LogWarning(
                    "No rows updated for targetCode: {TargetCode}. Target may not exist or conditions not met.",
                    targetCode);
                return false;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Error updating targetKey for targetCode: {TargetCode} to groupId: {GroupId}",
                targetCode,
                groupId);
            throw;
        }
    }
}

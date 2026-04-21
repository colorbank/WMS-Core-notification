using Microsoft.Extensions.Logging;
using WMS.Business.Repositories.LineNotification.Interfaces;
using WMS.Business.Services.LineNotification.Interfaces;
using WMS.Framework.Interfaces.Notification;
using WMS.Model.DTOs.Notification;

namespace WMS.Business.Services.LineNotification;

/// <summary>
/// Service สำหรับจัดการการอัพเดท targetKey ใน SYS_NotifyTarget
/// รวมถึง unsend message และส่งข้อความยืนยันทาง LINE
/// 
/// Dependencies:
/// - INotifyTargetRepository: สำหรับ query/update ฐานข้อมูล
/// - ILineNotificationService: สำหรับเรียก LINE API (unsend, reply)
/// - ILogger: สำหรับบันทึก log กิจกรรม (แทนการ log ลง database)
/// </summary>
public class NotifyTargetUpdateService : INotifyTargetUpdateService
{
    private readonly INotifyTargetRepository _targetRepository;
    private readonly ILineNotificationService _lineService;
    private readonly ILogger<NotifyTargetUpdateService> _logger;

    public NotifyTargetUpdateService(
        INotifyTargetRepository targetRepository,
        ILineNotificationService lineService,
        ILogger<NotifyTargetUpdateService> logger)
    {
        _targetRepository = targetRepository ?? throw new ArgumentNullException(nameof(targetRepository));
        _lineService = lineService ?? throw new ArgumentNullException(nameof(lineService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// ประมวลผลการอัพเดท targetKey
    /// </summary>
    public async Task<TargetUpdateResultDto> ProcessUpdateAsync(
        string targetCode,
        string groupId,
        string userId,
        string messageId,
        string replyToken,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation(
                "Processing update request for targetCode: {TargetCode}, GroupId: {GroupId}, UserId: {UserId}",
                targetCode, groupId, userId);

            // ========================================
            // Step 1: ตรวจสอบว่า target มีอยู่หรือไม่
            // ========================================
            var target = await _targetRepository.GetByTargetCodeAsync(targetCode, cancellationToken);

            if (target == null)
            {
                _logger.LogWarning(
                    "Target not found: {TargetCode}. MessageId: {MessageId}",
                    targetCode, messageId);

                // Unsend secret message
                await _lineService.UnsendMessageAsync(messageId, cancellationToken);

                // Send error message
                var errorMsg = $"? ไม่พบ Target Code: {targetCode} ในระบบ";
                await _lineService.SendReplyMessageAsync(replyToken, errorMsg, cancellationToken);

                return new TargetUpdateResultDto
                {
                    Success = false,
                    TargetCode = targetCode,
                    Message = errorMsg,
                    IsDuplicate = false,
                    PreviousTargetKey = null
                };
            }

            // ========================================
            // Step 2: ตรวจสอบว่ามี targetKey เดิมอยู่หรือไม่ (duplicate check)
            // ========================================
            var isDuplicate = !string.IsNullOrEmpty(target.TargetKey);
            var previousKey = target.TargetKey;

            _logger.LogInformation(
                "Target found: {TargetCode} (ID: {TargetID}). IsDuplicate: {IsDuplicate}, PreviousKey: {PreviousKey}",
                targetCode, target.NotifyTargetID, isDuplicate, previousKey ?? "(null)");

            // ========================================
            // Step 3: Update targetKey ในฐานข้อมูล (overwrite ถ้า duplicate)
            // ========================================
            var updated = await _targetRepository.UpdateTargetKeyAsync(
                targetCode, groupId, cancellationToken);

            if (!updated)
            {
                _logger.LogError(
                    "Failed to update database for {TargetCode}. No rows affected.",
                    targetCode);

                await _lineService.UnsendMessageAsync(messageId, cancellationToken);

                var errorMsg = $"? เกิดข้อผิดพลาดในการอัพเดท Group ID สำหรับ {targetCode}";
                await _lineService.SendReplyMessageAsync(replyToken, errorMsg, cancellationToken);

                return new TargetUpdateResultDto
                {
                    Success = false,
                    TargetCode = targetCode,
                    Message = errorMsg,
                    IsDuplicate = isDuplicate,
                    PreviousTargetKey = previousKey
                };
            }

            // ========================================
            // Step 4: Unsend secret message
            // ========================================
            await _lineService.UnsendMessageAsync(messageId, cancellationToken);

            // ========================================
            // Step 5: Send confirmation message (ไม่บอก duplicate, ไม่มี emoji พิเศษ)
            // ========================================
            var successMsg = $"? อัพเดทข้อมูลสำเร็จสำหรับ {targetCode}";

            await _lineService.SendReplyMessageAsync(replyToken, successMsg, cancellationToken);

            // ========================================
            // Step 6: Log success
            // ========================================
            _logger.LogInformation(
                "Successfully updated targetKey for {TargetCode}. GroupId: {GroupId}, IsDuplicate: {IsDuplicate}, PreviousKey: {PreviousKey}",
                targetCode, groupId, isDuplicate, previousKey ?? "(null)");

            return new TargetUpdateResultDto
            {
                Success = true,
                TargetCode = targetCode,
                Message = successMsg,
                IsDuplicate = isDuplicate,
                PreviousTargetKey = previousKey
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Exception while processing update for {TargetCode}. GroupId: {GroupId}, UserId: {UserId}",
                targetCode, groupId, userId);

            // Try to send error message (best effort)
            try
            {
                await _lineService.UnsendMessageAsync(messageId, cancellationToken);
                var errorMsg = "? เกิดข้อผิดพลาดในระบบ กรุณาลองใหม่อีกครั้ง";
                await _lineService.SendReplyMessageAsync(replyToken, errorMsg, cancellationToken);
            }
            catch (Exception innerEx)
            {
                _logger.LogError(innerEx,
                    "Failed to send error message to LINE. TargetCode: {TargetCode}",
                    targetCode);
                // Ignore error during error handling
            }

            return new TargetUpdateResultDto
            {
                Success = false,
                TargetCode = targetCode,
                Message = "System error occurred",
                IsDuplicate = false,
                PreviousTargetKey = null
            };
        }
    }
}

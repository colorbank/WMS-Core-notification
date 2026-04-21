using System.ComponentModel.DataAnnotations.Schema;

namespace WMS.Framework.Models.Notification;

/// <summary>
/// Entity Model สำหรับ map ข้อมูลจาก SYS_Notify_Outbox
/// ใช้กับ Dapper ORM
/// </summary>
public class NotifyOutbox
{
    [Column("notifyID")]
    public long NotifyId { get; set; }

    [Column("moduleID")]
    public int ModuleId { get; set; }

    [Column("templateID")]
    public int? TemplateId { get; set; }

    [Column("refDocID")]
    public long? RefDocId { get; set; }

    [Column("refDetailID")]
    public long? RefDetailId { get; set; }

    [Column("customerID")]
    public int? CustomerId { get; set; }

    [Column("supplierID")]
    public int? SupplierId { get; set; }

    [Column("userID")]
    public int? UserId { get; set; }

    [Column("notifyTargetID")]
    public int NotifyTargetId { get; set; }

    [Column("notifyType")]
    public string NotifyType { get; set; } = null!;

    [Column("messageText")]
    public string? MessageText { get; set; }

    [Column("messagePayloadJSON")]
    public string? MessagePayloadJson { get; set; }

    [Column("status")]
    public string Status { get; set; } = null!;

    [Column("retryCount")]
    public int RetryCount { get; set; }

    [Column("lastErrorMessage")]
    public string? LastErrorMessage { get; set; }

    [Column("scheduleTime")]
    public DateTime ScheduleTime { get; set; }

    [Column("sentTime")]
    public DateTime? SentTime { get; set; }

    [Column("lastTriedTime")]
    public DateTime? LastTriedTime { get; set; }

    [Column("isEnabled")]
    public bool IsEnabled { get; set; }

    [Column("isDeleted")]
    public bool IsDeleted { get; set; }

    // Navigation Properties (from JOIN)
    [Column("targetKey")]
    public string TargetKey { get; set; } = null!;  // LINE Group ID

    [Column("targetCode")]
    public string? TargetCode { get; set; }

    [Column("displayName")]
    public string? DisplayName { get; set; }

    [Column("targetType")]
    public string? TargetType { get; set; }

    [Column("templateCode")]
    public string? TemplateCode { get; set; }

    [Column("templateNameTH")]
    public string? TemplateNameTH { get; set; }

    [Column("templateNameEN")]
    public string? TemplateNameEN { get; set; }
}

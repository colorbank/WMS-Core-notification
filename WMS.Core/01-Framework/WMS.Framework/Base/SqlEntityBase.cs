using System.ComponentModel.DataAnnotations;

namespace WMS.Framework.Base;

/// <summary>
/// Abstract base class for all SQL database entities.
/// Provides common properties for auditing, soft delete, and concurrency control.
/// 
/// คลาสฐานสำหรับ Entity ในฐานข้อมูล SQL ทั้งหมด
/// จัดเตรียมคุณสมบัติทั่วไปสำหรับการ Audit, Soft Delete และควบคุม Concurrency
/// </summary>
/// <remarks>
/// <para>Features:</para>
/// <list type="bullet">
///     <item>Primary key of type int</item>
///     <item>Full audit trail (created/modified timestamps and user)</item>
///     <item>Soft delete support with IsDeleted flag</item>
///     <item>Optimistic concurrency with RowVersion</item>
/// </list>
/// 
/// <para>คุณสมบัติ:</para>
/// <list type="bullet">
///     <item>Primary Key ชนิด int</item>
///     <item>ระบบ Audit Trail แบบสมบูรณ์ (วันที่สร้าง/แก้ไข และผู้ใช้)</item>
///     <item>รองรับ Soft Delete ด้วย flag IsDeleted</item>
///     <item>Optimistic Concurrency ด้วย RowVersion</item>
/// </list>
/// </remarks>
public abstract class SqlEntityBase : IEntity
{
    /// <summary>
    /// Gets or sets the primary key identifier.
    /// รับหรือตั้งค่า Primary Key
    /// </summary>
    [Key]
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the date and time when the entity was created.
    /// รับหรือตั้งค่าวันที่และเวลาที่ Entity ถูกสร้าง
    /// </summary>
    /// <remarks>
    /// This property should be set automatically by the database context
    /// when SaveChanges is called for a new entity.
    /// 
    /// Property นี้ควรถูกตั้งค่าอัตโนมัติโดย Database Context
    /// เมื่อเรียก SaveChanges สำหรับ Entity ใหม่
    /// </remarks>
    [Required]
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Gets or sets the username or identifier of the user who created the entity.
    /// รับหรือตั้งค่าชื่อผู้ใช้หรือ ID ของผู้ที่สร้าง Entity
    /// </summary>
    [MaxLength(100)]
    public string? CreatedBy { get; set; }

    /// <summary>
    /// Gets or sets the date and time when the entity was last modified.
    /// รับหรือตั้งค่าวันที่และเวลาที่ Entity ถูกแก้ไขล่าสุด
    /// </summary>
    /// <remarks>
    /// This property should be updated automatically by the database context
    /// whenever SaveChanges is called for an existing entity.
    /// 
    /// Property นี้ควรถูกอัพเดทอัตโนมัติโดย Database Context
    /// ทุกครั้งที่เรียก SaveChanges สำหรับ Entity ที่มีอยู่แล้ว
    /// </remarks>
    public DateTime? ModifiedDate { get; set; }

    /// <summary>
    /// Gets or sets the username or identifier of the user who last modified the entity.
    /// รับหรือตั้งค่าชื่อผู้ใช้หรือ ID ของผู้ที่แก้ไข Entity ล่าสุด
    /// </summary>
    [MaxLength(100)]
    public string? ModifiedBy { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the entity has been soft deleted.
    /// รับหรือตั้งค่าที่บอกว่า Entity ถูก Soft Delete หรือไม่
    /// </summary>
    /// <remarks>
    /// When true, the entity is considered deleted but remains in the database
    /// for audit and recovery purposes. Queries should filter out deleted entities
    /// unless specifically requested.
    /// 
    /// เมื่อเป็น true หมายความว่า Entity ถูกลบแล้ว แต่ยังคงอยู่ในฐานข้อมูล
    /// เพื่อวัตถุประสงค์ในการ Audit และกู้คืนข้อมูล
    /// การ Query ควรกรอง Entity ที่ถูกลบออก เว้นแต่จะร้องขอโดยเฉพาะ
    /// </remarks>
    public bool IsDeleted { get; set; } = false;

    /// <summary>
    /// Gets or sets the concurrency token for optimistic concurrency control.
    /// รับหรือตั้งค่า Token สำหรับควบคุม Optimistic Concurrency
    /// </summary>
    /// <remarks>
    /// This byte array is automatically updated by the database on each update operation.
    /// It helps prevent lost updates in concurrent scenarios by detecting if the
    /// entity was modified by another transaction.
    /// 
    /// Byte array นี้จะถูกอัพเดทอัตโนมัติโดยฐานข้อมูลในแต่ละครั้งที่มีการอัพเดท
    /// ช่วยป้องกันการสูญหายของข้อมูลที่อัพเดทในสถานการณ์ที่มีการทำงานพร้อมกัน
    /// โดยการตรวจสอบว่า Entity ถูกแก้ไขโดย Transaction อื่นหรือไม่
    /// </remarks>
    [Timestamp]
    public byte[]? RowVersion { get; set; }
}

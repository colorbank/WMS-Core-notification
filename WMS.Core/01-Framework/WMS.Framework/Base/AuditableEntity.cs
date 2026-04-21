namespace WMS.Framework.Base;

/// <summary>
/// Provides extension methods and helpers for auditable entities.
/// ให้บริการ Extension Methods สำหรับจัดการข้อมูล Audit ของ Entity
/// </summary>
public static class AuditableEntityExtensions
{
    /// <summary>
    /// Sets audit information for a new entity.
    /// ตั้งค่าข้อมูล Audit สำหรับ Entity ใหม่
    /// </summary>
    /// <param name="entity">The entity to set audit information for.</param>
    /// <param name="createdBy">The username or ID of the creator. / ชื่อผู้ใช้หรือ ID ของผู้สร้าง</param>
    /// <remarks>
    /// This method sets:
    /// - CreatedDate to current UTC time
    /// - CreatedBy to the specified user
    /// 
    /// เมธอดนี้จะตั้งค่า:
    /// - CreatedDate เป็นเวลาปัจจุบัน (UTC)
    /// - CreatedBy เป็นผู้ใช้ที่ระบุ
    /// </remarks>
    public static void SetCreated(this SqlEntityBase entity, string? createdBy = null)
    {
        // ตั้งค่าวันที่สร้างเป็นเวลาปัจจุบัน UTC
        entity.CreatedDate = DateTime.UtcNow;
        // ตั้งค่าผู้สร้าง
        entity.CreatedBy = createdBy;
    }

    /// <summary>
    /// Sets audit information for a modified entity.
    /// ตั้งค่าข้อมูล Audit สำหรับ Entity ที่ถูกแก้ไข
    /// </summary>
    /// <param name="entity">The entity to set audit information for.</param>
    /// <param name="modifiedBy">The username or ID of the modifier. / ชื่อผู้ใช้หรือ ID ของผู้แก้ไข</param>
    /// <remarks>
    /// This method sets:
    /// - ModifiedDate to current UTC time
    /// - ModifiedBy to the specified user
    /// 
    /// เมธอดนี้จะตั้งค่า:
    /// - ModifiedDate เป็นเวลาปัจจุบัน (UTC)
    /// - ModifiedBy เป็นผู้ใช้ที่ระบุ
    /// </remarks>
    public static void SetModified(this SqlEntityBase entity, string? modifiedBy = null)
    {
        // ตั้งค่าวันที่แก้ไขเป็นเวลาปัจจุบัน UTC
        entity.ModifiedDate = DateTime.UtcNow;
        // ตั้งค่าผู้แก้ไข
        entity.ModifiedBy = modifiedBy;
    }

    /// <summary>
    /// Marks the entity as deleted (soft delete).
    /// ทำเครื่องหมาย Entity ว่าถูกลบ (Soft Delete - ไม่ลบข้อมูลจริง)
    /// </summary>
    /// <param name="entity">The entity to mark as deleted.</param>
    /// <param name="deletedBy">The username or ID of the user performing deletion. / ชื่อผู้ใช้หรือ ID ของผู้ลบ</param>
    /// <remarks>
    /// This method:
    /// - Sets IsDeleted to true
    /// - Updates ModifiedDate and ModifiedBy
    /// - Does NOT remove the entity from the database
    /// 
    /// เมธอดนี้จะ:
    /// - ตั้งค่า IsDeleted เป็น true
    /// - อัพเดท ModifiedDate และ ModifiedBy
    /// - ไม่ลบข้อมูลออกจากฐานข้อมูลจริง (Soft Delete)
    /// </remarks>
    public static void SetDeleted(this SqlEntityBase entity, string? deletedBy = null)
    {
        // ตั้งค่าสถานะเป็นถูกลบ
        entity.IsDeleted = true;
        // อัพเดทข้อมูลการแก้ไข
        entity.SetModified(deletedBy);
    }

    /// <summary>
    /// Restores a soft-deleted entity.
    /// กู้คืน Entity ที่ถูก Soft Delete
    /// </summary>
    /// <param name="entity">The entity to restore.</param>
    /// <param name="restoredBy">The username or ID of the user performing restoration. / ชื่อผู้ใช้หรือ ID ของผู้กู้คืน</param>
    public static void SetRestored(this SqlEntityBase entity, string? restoredBy = null)
    {
        // ยกเลิกสถานะถูกลบ
        entity.IsDeleted = false;
        // อัพเดทข้อมูลการแก้ไข
        entity.SetModified(restoredBy);
    }

    // NoSQL entity extensions
    // Extension methods สำหรับ NoSQL Entity
    
    /// <summary>
    /// Sets audit information for a new NoSQL document.
    /// ตั้งค่าข้อมูล Audit สำหรับเอกสาร NoSQL ใหม่
    /// </summary>
    public static void SetCreated(this NoSqlEntityBase entity, string? createdBy = null)
    {
        // ตั้งค่าวันที่สร้างเป็นเวลาปัจจุบัน UTC
        entity.CreatedDate = DateTime.UtcNow;
        // ตั้งค่าผู้สร้าง
        entity.CreatedBy = createdBy;
    }

    /// <summary>
    /// Sets audit information for a modified NoSQL document.
    /// ตั้งค่าข้อมูล Audit สำหรับเอกสาร NoSQL ที่ถูกแก้ไข
    /// </summary>
    public static void SetModified(this NoSqlEntityBase entity, string? modifiedBy = null)
    {
        // ตั้งค่าวันที่แก้ไขเป็นเวลาปัจจุบัน UTC
        entity.ModifiedDate = DateTime.UtcNow;
        // ตั้งค่าผู้แก้ไข
        entity.ModifiedBy = modifiedBy;
    }

    /// <summary>
    /// Marks the NoSQL document as deleted (soft delete).
    /// ทำเครื่องหมายเอกสาร NoSQL ว่าถูกลบ (Soft Delete)
    /// </summary>
    public static void SetDeleted(this NoSqlEntityBase entity, string? deletedBy = null)
    {
        // ตั้งค่าสถานะเป็นถูกลบ
        entity.IsDeleted = true;
        // อัพเดทข้อมูลการแก้ไข
        entity.SetModified(deletedBy);
    }

    /// <summary>
    /// Restores a soft-deleted NoSQL document.
    /// กู้คืนเอกสาร NoSQL ที่ถูก Soft Delete
    /// </summary>
    public static void SetRestored(this NoSqlEntityBase entity, string? restoredBy = null)
    {
        // ยกเลิกสถานะถูกลบ
        entity.IsDeleted = false;
        // อัพเดทข้อมูลการแก้ไข
        entity.SetModified(restoredBy);
    }
}

using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace WMS.Framework.Base;

/// <summary>
/// Abstract base class for all NoSQL database documents (MongoDB, CosmosDB).
/// Provides common properties for auditing and soft delete.
/// 
/// คลาสฐานสำหรับเอกสารในฐานข้อมูล NoSQL ทั้งหมด (MongoDB, CosmosDB)
/// จัดเตรียมคุณสมบัติทั่วไปสำหรับการ Audit และการลบแบบ Soft Delete
/// </summary>
/// <remarks>
/// <para>Features:</para>
/// <list type="bullet">
///     <item>Primary key of type string (ObjectId compatible)</item>
///     <item>Full audit trail (created/modified timestamps and user)</item>
///     <item>Soft delete support with IsDeleted flag</item>
///     <item>No RowVersion (NoSQL databases have different concurrency models)</item>
/// </list>
/// <para>MongoDB Specifics:</para>
/// <list type="bullet">
///     <item>Id is mapped to MongoDB's _id field</item>
///     <item>ObjectId is automatically generated if not provided</item>
///     <item>Supports both ObjectId strings and custom string IDs</item>
/// </list>
/// 
/// <para>คุณสมบัติ:</para>
/// <list type="bullet">
///     <item>Primary Key ชนิด string (รองรับ ObjectId)</item>
///     <item>ระบบ Audit Trail แบบสมบูรณ์ (วันที่สร้าง/แก้ไข และผู้ใช้)</item>
///     <item>รองรับ Soft Delete ด้วย flag IsDeleted</item>
///     <item>ไม่มี RowVersion (NoSQL ใช้โมเดล Concurrency แบบอื่น)</item>
/// </list>
/// <para>เฉพาะสำหรับ MongoDB:</para>
/// <list type="bullet">
///     <item>Id จะถูก map ไปยัง field _id ของ MongoDB</item>
///     <item>ObjectId จะถูกสร้างอัตโนมัติถ้าไม่ได้กำหนดค่า</item>
///     <item>รองรับทั้ง ObjectId string และ Custom String ID</item>
/// </list>
/// </remarks>
public abstract class NoSqlEntityBase : IEntity
{
    /// <summary>
    /// Gets or sets the primary key identifier as a string.
    /// รับหรือตั้งค่า Primary Key ในรูปแบบ string
    /// </summary>
    /// <remarks>
    /// For MongoDB:
    /// - Mapped to the _id field
    /// - Can be a MongoDB ObjectId (24-character hex string)
    /// - If null or empty, MongoDB will auto-generate an ObjectId
    /// For CosmosDB:
    /// - Used as the document ID
    /// - Must be unique within the partition
    /// 
    /// สำหรับ MongoDB:
    /// - จะถูก map ไปยัง field _id
    /// - สามารถเป็น MongoDB ObjectId (hex string 24 ตัวอักษร)
    /// - ถ้าเป็น null หรือว่าง MongoDB จะสร้าง ObjectId ให้อัตโนมัติ
    /// สำหรับ CosmosDB:
    /// - ใช้เป็น document ID
    /// - ต้องไม่ซ้ำกันภายใน partition เดียวกัน
    /// </remarks>
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = ObjectId.GenerateNewId().ToString();

    /// <summary>
    /// Gets or sets the date and time when the document was created.
    /// รับหรือตั้งค่าวันที่และเวลาที่เอกสารถูกสร้าง
    /// </summary>
    [BsonElement("createdDate")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Gets or sets the username or identifier of the user who created the document.
    /// รับหรือตั้งค่าชื่อผู้ใช้หรือ ID ของผู้ที่สร้างเอกสาร
    /// </summary>
    [BsonElement("createdBy")]
    public string? CreatedBy { get; set; }

    /// <summary>
    /// Gets or sets the date and time when the document was last modified.
    /// รับหรือตั้งค่าวันที่และเวลาที่เอกสารถูกแก้ไขล่าสุด
    /// </summary>
    [BsonElement("modifiedDate")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime? ModifiedDate { get; set; }

    /// <summary>
    /// Gets or sets the username or identifier of the user who last modified the document.
    /// รับหรือตั้งค่าชื่อผู้ใช้หรือ ID ของผู้ที่แก้ไขเอกสารล่าสุด
    /// </summary>
    [BsonElement("modifiedBy")]
    public string? ModifiedBy { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the document has been soft deleted.
    /// รับหรือตั้งค่าที่บอกว่าเอกสารถูก Soft Delete หรือไม่
    /// </summary>
    /// <remarks>
    /// When true, the document is considered deleted but remains in the database
    /// for audit and recovery purposes. Queries should filter out deleted documents
    /// unless specifically requested.
    /// 
    /// เมื่อเป็น true หมายความว่าเอกสารถูกลบแล้ว แต่ยังคงอยู่ในฐานข้อมูล
    /// เพื่อวัตถุประสงค์ในการ Audit และกู้คืนข้อมูล
    /// การ Query ควรกรองเอกสารที่ถูกลบออก เว้นแต่จะร้องขอโดยเฉพาะ
    /// </remarks>
    [BsonElement("isDeleted")]
    public bool IsDeleted { get; set; } = false;

    /// <summary>
    /// Gets or sets an optional ETag for optimistic concurrency control.
    /// รับหรือตั้งค่า ETag สำหรับควบคุม Optimistic Concurrency (ไม่บังคับ)
    /// </summary>
    /// <remarks>
    /// For CosmosDB: Maps to the _etag system property
    /// For MongoDB: Can be used with custom concurrency logic
    /// 
    /// สำหรับ CosmosDB: จะถูก map ไปยัง property _etag ของระบบ
    /// สำหรับ MongoDB: สามารถใช้กับ Custom Concurrency Logic ได้
    /// </remarks>
    [BsonElement("etag")]
    [BsonIgnoreIfNull]
    public string? ETag { get; set; }
}

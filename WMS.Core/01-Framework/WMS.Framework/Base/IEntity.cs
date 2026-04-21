namespace WMS.Framework.Base;

/// <summary>
/// Marker interface for all entities in the system.
/// Used as a constraint in generic repository implementations.
/// 
/// อินเทอร์เฟซหลักสำหรับ Entity ทั้งหมดในระบบ
/// ใช้เป็นข้อจำกัด (constraint) ใน Generic Repository
/// </summary>
/// <remarks>
/// This interface doesn't define any properties, allowing for flexible entity design
/// while maintaining type safety in repository operations.
/// Both SQL entities (with int Id) and NoSQL documents (with string Id) implement this.
/// 
/// อินเทอร์เฟซนี้ไม่กำหนดคุณสมบัติใดๆ เพื่อให้มีความยืดหยุ่นในการออกแบบ Entity
/// ในขณะที่ยังคงความปลอดภัยด้านประเภทข้อมูล (type safety) ในการทำงานของ Repository
/// ทั้ง SQL Entity (ที่มี Id เป็น int) และ NoSQL Document (ที่มี Id เป็น string) สามารถ implement ได้
/// </remarks>
public interface IEntity
{
    // Pure marker interface - no members
    // Implementations will define their own Id property
    
    // อินเทอร์เฟซแบบ Marker - ไม่มีสมาชิกใดๆ
    // คลาสที่ implement จะกำหนด property Id ของตัวเองแทน
}

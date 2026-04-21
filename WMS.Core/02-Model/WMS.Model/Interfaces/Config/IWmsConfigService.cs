using WMS.Model.DTOs.Config;

namespace WMS.Model.Interfaces.Config
{
    /// <summary>
    /// Interface สำหรับจัดการข้อมูลการตั้งค่าระบบ WMS (Warehouse Management System)
    /// ใช้สำหรับ CRUD operations กับตาราง MAS_WMS_Config ในฐานข้อมูล
    /// รองรับการตั้งค่าต่างๆ เช่น การจัดเก็บสินค้า, การจับคู่ขนาด, สถานะเอกสาร, และพารามิเตอร์ระบบอื่นๆ
    /// </summary>
    /// <remarks>
    /// Service นี้จะถูก implement โดย WmsConfigService ใน Business Layer
    /// ใช้ Dapper ORM สำหรับการเข้าถึงฐานข้อมูล SQL Server
    /// </remarks>
    public interface IWmsConfigService
    {
        /// <summary>
        /// ดึงข้อมูลการตั้งค่าระบบ WMS ทั้งหมดจากฐานข้อมูล
        /// </summary>
        /// <returns>
        /// Collection ของ <see cref="WmsConfigModel"/> ที่มีสถานะ IsDeleted = false
        /// เรียงลำดับตาม MAS_WMS_ConfigID
        /// </returns>
        /// <remarks>
        /// - จะดึงเฉพาะข้อมูลที่ยังไม่ถูกลบ (IsDeleted = 0)
        /// - ใช้สำหรับแสดงรายการการตั้งค่าทั้งหมดในระบบ
        /// - รองรับการตั้งค่าหลายรายการ (multi-configuration)
        /// </remarks>
        Task<IEnumerable<WmsConfigModel>> GetAllAsync();

        /// <summary>
        /// ดึงข้อมูลการตั้งค่าระบบ WMS ตาม ID ที่ระบุ
        /// </summary>
        /// <param name="id">รหัสการตั้งค่า WMS (MAS_WMS_ConfigID) ที่ต้องการค้นหา</param>
        /// <returns>
        /// <see cref="WmsConfigModel"/> ถ้าพบข้อมูลและยังไม่ถูกลบ, 
        /// หรือ null ถ้าไม่พบข้อมูลหรือข้อมูลถูกลบไปแล้ว
        /// </returns>
        /// <remarks>
        /// - ใช้สำหรับดึงรายละเอียดการตั้งค่าเฉพาะรายการ
        /// - ตรวจสอบเงื่อนไข IsDeleted = 0 ด้วย
        /// - ใช้ใน API endpoint GET /api/config/{id}
        /// </remarks>
        /// <exception cref="ArgumentException">ถ้า id มีค่าน้อยกว่าหรือเท่ากับ 0</exception>
        Task<WmsConfigModel?> GetByIdAsync(int id);

        /// <summary>
        /// สร้างการตั้งค่าระบบ WMS รายการใหม่ในฐานข้อมูล
        /// </summary>
        /// <param name="model">
        /// โมเดลข้อมูลการตั้งค่า WMS ที่ต้องการสร้าง (ไม่ต้องระบุ MAS_WMS_ConfigID)
        /// ระบบจะกำหนด CreateDate และ UpdateDate อัตโนมัติ
        /// </param>
        /// <returns>
        /// รหัส ID ของการตั้งค่าที่สร้างใหม่ (MAS_WMS_ConfigID) จาก SCOPE_IDENTITY()
        /// </returns>
        /// <remarks>
        /// - ระบบจะตั้งค่า CreateDate และ UpdateDate เป็นเวลาปัจจุบันอัตโนมัติ
        /// - ต้องระบุ CreatedBy (User ID ของผู้สร้าง) และ CreateByIP (IP Address)
        /// - IsDeleted จะถูกตั้งค่าเป็น false โดยอัตโนมัติ
        /// - ใช้ใน API endpoint POST /api/config
        /// </remarks>
        /// <exception cref="ArgumentNullException">ถ้า model เป็น null</exception>
        /// <exception cref="InvalidOperationException">ถ้าเกิดข้อผิดพลาดในการบันทึกข้อมูล</exception>
        Task<int> CreateAsync(WmsConfigModel model);

        /// <summary>
        /// แก้ไขข้อมูลการตั้งค่าระบบ WMS ที่มีอยู่ในฐานข้อมูล
        /// </summary>
        /// <param name="model">
        /// โมเดลข้อมูลการตั้งค่า WMS ที่ต้องการแก้ไข (ต้องระบุ MAS_WMS_ConfigID)
        /// ระบบจะอัพเดท UpdateDate อัตโนมัติ
        /// </param>
        /// <returns>
        /// true ถ้าการแก้ไขสำเร็จ (มีการอัพเดทข้อมูล 1 แถวขึ้นไป), 
        /// false ถ้าไม่พบข้อมูลที่ต้องการแก้ไข
        /// </returns>
        /// <remarks>
        /// - ต้องระบุ MAS_WMS_ConfigID ที่ต้องการแก้ไข
        /// - ระบบจะอัพเดท UpdateDate เป็นเวลาปัจจุบันอัตโนมัติ
        /// - ต้องระบุ UpdateBy (User ID ของผู้แก้ไข) และ UpdateByIP (IP Address)
        /// - ไม่สามารถแก้ไข CreateDate, CreatedBy, CreateByIP
        /// - ใช้ใน API endpoint PUT /api/config/{id}
        /// </remarks>
        /// <exception cref="ArgumentNullException">ถ้า model เป็น null</exception>
        /// <exception cref="ArgumentException">ถ้า MAS_WMS_ConfigID มีค่าน้อยกว่าหรือเท่ากับ 0</exception>
        /// <exception cref="InvalidOperationException">ถ้าเกิดข้อผิดพลาดในการอัพเดทข้อมูล</exception>
        Task<bool> UpdateAsync(WmsConfigModel model);

        /// <summary>
        /// ลบข้อมูลการตั้งค่าระบบ WMS แบบ Soft Delete (ไม่ลบจริงในฐานข้อมูล)
        /// </summary>
        /// <param name="id">รหัสการตั้งค่า WMS (MAS_WMS_ConfigID) ที่ต้องการลบ</param>
        /// <returns>
        /// true ถ้าการลบสำเร็จ (มีการอัพเดท IsDeleted = true), 
        /// false ถ้าไม่พบข้อมูลที่ต้องการลบ
        /// </returns>
        /// <remarks>
        /// - เป็นการ Soft Delete โดยการเปลี่ยนค่า IsDeleted = true แทนการลบข้อมูลจริง
        /// - ข้อมูลจะยังคงอยู่ในฐานข้อมูล แต่จะไม่แสดงในการ query ปกติ
        /// - อัพเดท UpdateDate เป็นเวลาปัจจุบันด้วย
        /// - สามารถกู้คืนข้อมูลได้โดยการเปลี่ยน IsDeleted = false
        /// - ใช้ใน API endpoint DELETE /api/config/{id}
        /// </remarks>
        /// <exception cref="ArgumentException">ถ้า id มีค่าน้อยกว่าหรือเท่ากับ 0</exception>
        /// <exception cref="InvalidOperationException">ถ้าเกิดข้อผิดพลาดในการลบข้อมูล</exception>
        Task<bool> DeleteAsync(int id);
    }
}

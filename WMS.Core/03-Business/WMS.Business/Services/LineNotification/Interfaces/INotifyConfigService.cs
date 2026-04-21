using WMS.Model.DTOs.Config;

namespace WMS.Business.Services.LineNotification.Interfaces;

/// <summary>
/// Interface สำหรับ Service จัดการข้อมูลการตั้งค่า LINE Notification
/// ใช้สำหรับดึงข้อมูล configuration จากฐานข้อมูล (SYS_NogifyConfig)
/// 
/// หมายเหตุ:
/// - ข้อมูลจะถูก cache ใน memory เพื่อลด database queries
/// - ถ้าไม่พบข้อมูลจะ throw ConfigurationNotFoundException
/// </summary>
public interface INotifyConfigService
{
    /// <summary>
    /// ดึงข้อมูลการตั้งค่า LINE Notification จากฐานข้อมูล
    /// 
    /// Flow:
    /// 1. เช็ค Memory Cache ก่อน (key: "LineNotificationConfig")
    /// 2. ถ้าไม่มีใน Cache ? Query จาก database (SYS_NogifyConfig WHERE notifyConfigID = 1)
    /// 3. Validate ข้อมูล (ทุก field ต้องไม่เป็น null/empty)
    /// 4. แปลง ImgAllowedExtensions จาก CSV string ? string array
    /// 5. Map Entity ? DTO
    /// 6. Cache ผลลัพธ์ (Sliding expiration 60 นาที)
    /// 7. Return DTO
    /// </summary>
    /// <returns>DTO ที่มีข้อมูลการตั้งค่า LINE Notification พร้อมใช้งาน</returns>
    /// <exception cref="Exceptions.ConfigurationNotFoundException">
    /// เมื่อไม่พบข้อมูล configuration ในฐานข้อมูล (notifyConfigID = 1)
    /// หรือข้อมูล validation ไม่ผ่าน
    /// </exception>
    Task<LineNotificationSettings> GetConfigAsync();
}

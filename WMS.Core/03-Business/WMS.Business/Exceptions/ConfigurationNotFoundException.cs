namespace WMS.Business.Exceptions;

/// <summary>
/// Exception ที่ใช้สำหรับกรณีที่ไม่พบข้อมูล Configuration ในฐานข้อมูล
/// ใช้เมื่อ Query หา LINE Notification Config แล้วไม่เจอข้อมูล
/// </summary>
public class ConfigurationNotFoundException : Exception
{
    /// <summary>
    /// Constructor พื้นฐาน - สร้าง Exception พร้อม error message
    /// </summary>
    /// <param name="message">ข้อความอธิบายข้อผิดพลาด</param>
    public ConfigurationNotFoundException(string message) : base(message)
    {
    }

    /// <summary>
    /// Constructor แบบเต็ม - สร้าง Exception พร้อม inner exception
    /// ใช้เมื่อต้องการ wrap exception อื่นไว้ด้วย
    /// </summary>
    /// <param name="message">ข้อความอธิบายข้อผิดพลาด</param>
    /// <param name="innerException">Exception ต้นเหตุที่เกิดขึ้นก่อนหน้า</param>
    public ConfigurationNotFoundException(string message, Exception innerException) 
        : base(message, innerException)
    {
    }
}

namespace WMS.Model.DTOs.Config;

/// <summary>
/// DTO Model สำหรับข้อมูลการตั้งค่า LINE Notification
/// ใช้สำหรับส่งข้อมูลจาก Service ไปยัง Controllers/Consumers
/// 
/// ความแตกต่างจาก Entity (NotifyConfig):
/// - ImgAllowedExtensions เป็น string[] แทน string (แปลงจาก CSV แล้ว)
/// - เป็น Flat model (ไม่มี nested class) เพื่อความง่ายในการใช้งาน
/// - ไม่มี NotifyConfigId (ไม่จำเป็นสำหรับ consumer)
/// </summary>
public class LineNotificationSettings
{
    // ========================================
    // API Configuration
    // ========================================

    /// <summary>
    /// API Token Key สำหรับ authentication
    /// ใช้ตรวจสอบสิทธิ์การเข้าถึง API endpoints
    /// </summary>
    public string TokenKey { get; set; } = null!;

    /// <summary>
    /// LINE Channel Access Token
    /// ใช้สำหรับเรียก LINE Messaging API
    /// ต้องเป็น long-lived access token
    /// </summary>
    public string ChannelAccessToken { get; set; } = null!;

    /// <summary>
    /// LINE Channel Secret
    /// ใช้ตรวจสอบความถูกต้องของ webhook signature จาก LINE
    /// ป้องกันการปลอมแปลง webhook requests
    /// </summary>
    public string ChannelSecret { get; set; } = null!;

    /// <summary>
    /// OutBox Status สำหรับกรองข้อมูล (Optional)
    /// Format: CSV string เช่น "NEW,FAIL"
    /// ใช้สำหรับระบุ status ที่ต้องการประมวลผล
    /// </summary>
    public string? ConfOutBoxStatus { get; set; }

    /// <summary>
    /// เวลาต่อรอบในการส่ง Notification (หน่วย: วินาที)
    /// ใช้กำหนดระยะเวลา interval ในการส่ง notification แต่ละรอบ
    /// </summary>
    public int ConfTimeSendSec { get; set; }

    /// <summary>
    /// เปิด/ปิดการส่งข้อความอัตโนมัติผ่าน Background Service
    /// true = เปิดการส่งอัตโนมัติ, false = ปิดการส่งอัตโนมัติ
    /// Default: false
    /// เมื่อปิด Background Service จะไม่ query database และไม่ส่งข้อความ
    /// </summary>
    public bool ConfEnableAutoSendMSG { get; set; }

    // ========================================
    // Image Upload Configuration
    // ========================================

    /// <summary>
    /// โฟลเดอร์สำหรับเก็บรูปภาพชั่วคราว
    /// เช่น: "wwwroot/temp"
    /// รูปภาพจะถูกลบอัตโนมัติตาม FileRetentionMinutes
    /// </summary>
    public string ImgTempFolderPath { get; set; } = null!;

    /// <summary>
    /// Base URL สำหรับ public access ถึงรูปภาพที่อัปโหลด
    /// ต้องเป็น HTTPS เพื่อให้ LINE ใช้งานได้
    /// เช่น: "https://nprocess.homeip.net"
    /// </summary>
    public string ImgPublicBaseUrl { get; set; } = null!;

    /// <summary>
    /// ระยะเวลาเก็บไฟล์ชั่วคราว (นาที)
    /// หลังจากนี้ไฟล์จะถูกลบโดย TempFileCleanupService
    /// ค่าแนะนำ: 60 นาที
    /// </summary>
    public int ImgFileRetentionMinutes { get; set; }

    /// <summary>
    /// ขนาดไฟล์สูงสุดที่อนุญาต (bytes)
    /// ตาม LINE specification: original image max 10MB
    /// 10MB = 10485760 bytes
    /// </summary>
    public int ImgMaxFileSizeBytes { get; set; }

    /// <summary>
    /// นามสกุลไฟล์ที่อนุญาตให้อัปโหลด (string array)
    /// แปลงมาจาก CSV string ในฐานข้อมูล
    /// เช่น: [".jpg", ".jpeg", ".png"]
    /// </summary>
    public string[] ImgAllowedExtensions { get; set; } = Array.Empty<string>();

    /// <summary>
    /// เปิดใช้งาน auto-resize ถ้ารูปใหญ่เกิน MaxWidth/MaxHeight
    /// true = resize อัตโนมัติโดยรักษา aspect ratio
    /// false = reject ถ้าขนาดเกินกำหนด
    /// </summary>
    public bool ImgEnableAutoResize { get; set; }

    /// <summary>
    /// ความกว้างสูงสุดของรูป (pixels)
    /// รูปที่ใหญ่กว่านี้จะถูก resize ลง (ถ้า EnableAutoResize = true)
    /// ค่าแนะนำ: 2048 pixels
    /// </summary>
    public int ImgMaxWidth { get; set; }

    /// <summary>
    /// ความสูงสูงสุดของรูป (pixels)
    /// รูปที่ใหญ่กว่านี้จะถูก resize ลง (ถ้า EnableAutoResize = true)
    /// ค่าแนะนำ: 2048 pixels
    /// </summary>
    public int ImgMaxHeight { get; set; }

    /// <summary>
    /// คุณภาพการบีบอัด JPEG (1-100)
    /// ค่ามาก = คุณภาพดี แต่ไฟล์ใหญ่
    /// ค่าแนะนำ: 85 (balance ระหว่างคุณภาพและขนาดไฟล์)
    /// </summary>
    public int ImgJpegQuality { get; set; }

    /// <summary>
    /// จำนวนรูปสูงสุดที่สามารถส่งใน 1 request
    /// ตาม LINE API limitation: max 5 messages per request
    /// </summary>
    public int ImgMaxImagesPerRequest { get; set; }

    /// <summary>
    /// Base URL สำหรับ Image Proxy endpoint
    /// ใช้แปลง HTTP image URLs เป็น HTTPS สำหรับ LINE Carousel
    /// เช่น: "https://nprocess.homeip.net/api/v1/imageproxy"
    /// </summary>
    public string ImageProxyBaseUrl { get; set; } = null!;
}

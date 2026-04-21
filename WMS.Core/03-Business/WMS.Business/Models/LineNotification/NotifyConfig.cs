using System.ComponentModel.DataAnnotations.Schema;

namespace WMS.Business.Models.LineNotification;

/// <summary>
/// Entity Model สำหรับ map ข้อมูลจากตาราง SYS_NogifyConfig
/// ใช้กับ Dapper ORM สำหรับ Query ข้อมูลการตั้งค่า LINE Notification
/// 
/// หมายเหตุ: 
/// - Property names ใช้ C# Convention (PascalCase)
/// - ใช้ [Column] attribute เพื่อ map กับ column names ในฐานข้อมูล
/// - Dapper ใช้ [Column] attribute ใน System.ComponentModel.DataAnnotations.Schema
/// </summary>
public class NotifyConfig
{
    /// <summary>
    /// รหัสการตั้งค่า Notification (Primary Key)
    /// Map กับ column: notifyConfigID
    /// </summary>
    [Column("notifyConfigID")]
    public int NotifyConfigId { get; set; }

    /// <summary>
    /// API Token Key สำหรับ authentication
    /// Map กับ column: confTokenKey
    /// ใช้สำหรับตรวจสอบสิทธิ์การเข้าถึง API
    /// </summary>
    [Column("confTokenKey")]
    public string TokenKey { get; set; } = null!;

    /// <summary>
    /// LINE Channel Access Token
    /// Map กับ column: confChannelAccessToken
    /// ใช้สำหรับเรียก LINE Messaging API
    /// </summary>
    [Column("confChannelAccessToken")]
    public string ChannelAccessToken { get; set; } = null!;

    /// <summary>
    /// LINE Channel Secret
    /// Map กับ column: confChannelSecret
    /// ใช้สำหรับตรวจสอบ webhook signature จาก LINE
    /// </summary>
    [Column("confChannelSecret")]
    public string ChannelSecret { get; set; } = null!;

    /// <summary>
    /// OutBox Status สำหรับกรองข้อมูล (Optional)
    /// Map กับ column: confOutBoxStatus
    /// Format: CSV string เช่น "NEW,FAIL"
    /// ใช้สำหรับระบุ status ที่ต้องการประมวลผล
    /// </summary>
    [Column("confOutBoxStatus")]
    public string? ConfOutBoxStatus { get; set; }

    /// <summary>
    /// เวลาต่อรอบในการส่ง Notification (หน่วย: วินาที)
    /// Map กับ column: confTimeSendSec
    /// ใช้กำหนดระยะเวลา interval ในการส่ง notification แต่ละรอบ
    /// </summary>
    [Column("confTimeSendSec")]
    public int ConfTimeSendSec { get; set; }

    /// <summary>
    /// เปิด/ปิดการส่งข้อความอัตโนมัติผ่าน Background Service
    /// Map กับ column: confEnableAutoSendMSG
    /// true = เปิดการส่งอัตโนมัติ, false = ปิดการส่งอัตโนมัติ
    /// Default: false
    /// </summary>
    [Column("confEnableAutoSendMSG")]
    public bool ConfEnableAutoSendMSG { get; set; }

    // ========================================
    // Image Configuration Properties
    // ========================================

    /// <summary>
    /// โฟลเดอร์สำหรับเก็บรูปภาพชั่วคราว
    /// Map กับ column: imgTempFolderPath
    /// เช่น: "wwwroot/temp"
    /// </summary>
    [Column("imgTempFolderPath")]
    public string ImgTempFolderPath { get; set; } = null!;

    /// <summary>
    /// Base URL สำหรับ public access ถึงรูปภาพ
    /// Map กับ column: imgPublicBaseUrl
    /// เช่น: "https://nprocess.homeip.net"
    /// </summary>
    [Column("imgPublicBaseUrl")]
    public string ImgPublicBaseUrl { get; set; } = null!;

    /// <summary>
    /// ระยะเวลาเก็บไฟล์ชั่วคราว (หน่วย: นาที)
    /// Map กับ column: imgFileRetentionMinutes
    /// หลังจากนี้ไฟล์จะถูกลบโดย Background Service
    /// </summary>
    [Column("imgFileRetentionMinutes")]
    public int ImgFileRetentionMinutes { get; set; }

    /// <summary>
    /// ขนาดไฟล์สูงสุดที่อนุญาต (หน่วย: bytes)
    /// Map กับ column: imgMaxFileSizeBytes
    /// ตาม LINE spec: original image max 10MB (10485760 bytes)
    /// </summary>
    [Column("imgMaxFileSizeBytes")]
    public int ImgMaxFileSizeBytes { get; set; }

    /// <summary>
    /// นามสกุลไฟล์ที่อนุญาตให้อัปโหลด (เก็บเป็น CSV string)
    /// Map กับ column: imgAllowedExtensions
    /// Format: "\".jpg\", \".jpeg\",\".png\""
    /// จะถูกแปลงเป็น string[] ใน DTO
    /// </summary>
    [Column("imgAllowedExtensions")]
    public string ImgAllowedExtensions { get; set; } = null!;

    /// <summary>
    /// เปิดใช้งาน auto-resize ถ้ารูปใหญ่เกินไป
    /// Map กับ column: imgEnableAutoResize
    /// true = resize อัตโนมัติ, false = reject ถ้าใหญ่เกิน
    /// </summary>
    [Column("imgEnableAutoResize")]
    public bool ImgEnableAutoResize { get; set; }

    /// <summary>
    /// ความกว้างสูงสุดของรูป (หน่วย: pixels)
    /// Map กับ column: imgMaxWidth
    /// จะ resize ลงโดยรักษา aspect ratio
    /// </summary>
    [Column("imgMaxWidth")]
    public int ImgMaxWidth { get; set; }

    /// <summary>
    /// ความสูงสูงสุดของรูป (หน่วย: pixels)
    /// Map กับ column: imgMaxHeight
    /// จะ resize ลงโดยรักษา aspect ratio
    /// </summary>
    [Column("imgMaxHeight")]
    public int ImgMaxHeight { get; set; }

    /// <summary>
    /// คุณภาพ JPEG compression (0-100)
    /// Map กับ column: imgJpegQuality
    /// ค่าแนะนำ: 85 = คุณภาพดี ขนาดไฟล์เหมาะสม
    /// </summary>
    [Column("imgJpegQuality")]
    public int ImgJpegQuality { get; set; }

    /// <summary>
    /// จำนวนรูปสูงสุดต่อ 1 request
    /// Map กับ column: imgMaxImagesPerRequest
    /// ตาม LINE spec: max 5 messages per request
    /// </summary>
    [Column("imgMaxImagesPerRequest")]
    public int ImgMaxImagesPerRequest { get; set; }

    /// <summary>
    /// Base URL สำหรับ Image Proxy endpoint
    /// Map กับ column: ImageProxyBaseUrl
    /// ใช้แปลง HTTP URLs เป็น HTTPS สำหรับ LINE Carousel
    /// เช่น: "https://nprocess.homeip.net/api/v1/imageproxy"
    /// </summary>
    [Column("ImageProxyBaseUrl")]
    public string ImageProxyBaseUrl { get; set; } = null!;
}

namespace WMS.Framework.Configurations;

/// <summary>
/// Configuration สำหรับ LINE Notification System
/// ใช้ร่วมกับ IOptions pattern สำหรับ dependency injection
/// </summary>
public class LineNotificationConfig
{
    /// <summary>
    /// Section name ใน appsettings.json
    /// </summary>
    public const string SectionName = "LineNotification";

    /// <summary>
    /// LINE Channel Access Token สำหรับเรียก Messaging API
    /// </summary>
    public string ChannelAccessToken { get; set; } = string.Empty;

    /// <summary>
    /// LINE Channel Secret สำหรับตรวจสอบ webhook signature
    /// </summary>
    public string ChannelSecret { get; set; } = string.Empty;

    /// <summary>
    /// การตั้งค่าสำหรับการจัดการรูปภาพ
    /// </summary>
    public ImageConfig Image { get; set; } = new();

    /// <summary>
    /// Nested configuration class สำหรับการจัดการรูปภาพ
    /// </summary>
    public class ImageConfig
    {
        /// <summary>
        /// โฟลเดอร์สำหรับเก็บไฟล์ชั่วคราว
        /// </summary>
        public string TempFolderPath { get; set; } = "wwwroot/temp";

        /// <summary>
        /// Base URL สำหรับ public access (HTTPS required สำหรับ LINE)
        /// </summary>
        public string PublicBaseUrl { get; set; } = string.Empty;

        /// <summary>
        /// ระยะเวลาเก็บไฟล์ชั่วคราว (นาที)
        /// </summary>
        public int FileRetentionMinutes { get; set; } = 60;

        /// <summary>
        /// ขนาดไฟล์สูงสุด (bytes) - LINE limit: 10MB
        /// </summary>
        public long MaxFileSizeBytes { get; set; } = 10485760; // 10MB

        /// <summary>
        /// นามสกุลไฟล์ที่อนุญาต
        /// </summary>
        public string[] AllowedExtensions { get; set; } = { ".jpg", ".jpeg", ".png" };

        /// <summary>
        /// เปิดใช้งาน auto-resize
        /// </summary>
        public bool EnableAutoResize { get; set; } = true;

        /// <summary>
        /// ความกว้างสูงสุดของรูป (pixels)
        /// </summary>
        public int MaxWidth { get; set; } = 2048;

        /// <summary>
        /// ความสูงสูงสุดของรูป (pixels)
        /// </summary>
        public int MaxHeight { get; set; } = 2048;

        /// <summary>
        /// คุณภาพ JPEG compression (0-100)
        /// </summary>
        public int JpegQuality { get; set; } = 85;

        /// <summary>
        /// จำนวนรูปสูงสุดต่อ request
        /// </summary>
        public int MaxImagesPerRequest { get; set; } = 5;

        /// <summary>
        /// Base URL สำหรับ Image Proxy endpoint
        /// ใช้แปลง HTTP URLs เป็น HTTPS
        /// </summary>
        public string ImageProxyBaseUrl { get; set; } = string.Empty;
    }
}

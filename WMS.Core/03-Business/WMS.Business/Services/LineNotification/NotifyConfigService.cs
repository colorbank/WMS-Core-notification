using Dapper;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using WMS.Business.Exceptions;
using WMS.Business.Models.LineNotification;
using WMS.Business.Services.LineNotification.Interfaces;
using WMS.Framework.Data.Interfaces;
using WMS.Model.DTOs.Config;

namespace WMS.Business.Services.LineNotification;

/// <summary>
/// Service สำหรับจัดการข้อมูลการตั้งค่า LINE Notification จากฐานข้อมูล
/// ใช้ Dapper ORM pattern เหมือนกับ WmsConfigService
/// มีการ Cache ข้อมูลเพื่อลด database queries
/// </summary>
public class NotifyConfigService : INotifyConfigService
{
    private readonly IDbConnectionFactory _connectionFactory;
    private readonly IMemoryCache _cache;
    private readonly ILogger<NotifyConfigService> _logger;

    /// <summary>
    /// Cache Key สำหรับเก็บ LINE Notification Configuration
    /// ใช้เป็น key เดียวเพราะมี config เดียว (ID = 1)
    /// </summary>
    private const string CacheKey = "LineNotificationConfig";

    /// <summary>
    /// Constructor - Inject dependencies
    /// </summary>
    /// <param name="connectionFactory">Factory สำหรับสร้าง database connection (Dapper)</param>
    /// <param name="cache">Memory cache สำหรับ cache configuration</param>
    /// <param name="logger">Logger สำหรับบันทึก log</param>
    public NotifyConfigService(
        IDbConnectionFactory connectionFactory,
        IMemoryCache cache,
        ILogger<NotifyConfigService> logger)
    {
        _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
        _cache = cache ?? throw new ArgumentNullException(nameof(cache));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// ดึงข้อมูลการตั้งค่า LINE Notification จากฐานข้อมูล (พร้อม Cache)
    /// 
    /// Flow:
    /// 1. ตรวจสอบ Cache ก่อน
    /// 2. ถ้าไม่มี ? Query จาก database
    /// 3. Validate ข้อมูล
    /// 4. Map Entity ? DTO
    /// 5. Cache ผลลัพธ์ (60 นาที)
    /// </summary>
    /// <returns>LINE Notification Configuration DTO</returns>
    /// <exception cref="ConfigurationNotFoundException">เมื่อไม่พบข้อมูลหรือ validation ไม่ผ่าน</exception>
    public async Task<LineNotificationSettings> GetConfigAsync()
    {
        // ลอง get จาก cache ก่อน, ถ้าไม่มีจึง execute factory method
        return await _cache.GetOrCreateAsync(CacheKey, async entry =>
        {
            // ตั้งค่า Cache expiration: Sliding = 60 นาที
            // ถ้าไม่มีการเรียกใช้เกิน 60 นาที cache จะหมดอายุ
            entry.SlidingExpiration = TimeSpan.FromMinutes(60);
            
            // Phase 3 Fix: ระบุ size สำหรับ cache entry (ประมาณ 2 KB)
            // เพราะ Program.cs ตั้งค่า SizeLimit = 100 MB
            entry.SetSize(2048); // 2 KB สำหรับ config object

            _logger.LogInformation("Loading LINE Notification configuration from database...");

            // Query ข้อมูลจาก database ด้วย Dapper
            var config = await LoadConfigFromDatabaseAsync();

            // ตรวจสอบว่าพบข้อมูลหรือไม่
            if (config == null)
            {
                _logger.LogError("LINE Notification configuration not found in database (ID=1)");
                throw new ConfigurationNotFoundException(
                    "LINE Notification configuration not found in database (ID=1). " +
                    "Please ensure SYS_NogifyConfig table has a record with notifyConfigID=1.");
            }

            // Validate ข้อมูล - ถ้าไม่ผ่านจะ throw exception
            ValidateConfig(config);

            _logger.LogInformation(
                "LINE Notification configuration loaded successfully from database (ID={ConfigId})",
                config.NotifyConfigId);

            // แปลง Entity ? DTO
            return MapToSettings(config);
        }) ?? throw new ConfigurationNotFoundException("Failed to load LINE Notification configuration");
    }

    /// <summary>
    /// Query ข้อมูล configuration จากฐานข้อมูลด้วย Dapper
    /// ใช้ IDbConnectionFactory pattern เหมือน WmsConfigService
    /// </summary>
    /// <returns>Entity จาก database หรือ null ถ้าไม่พบ</returns>
    private async Task<NotifyConfig?> LoadConfigFromDatabaseAsync()
    {
        // SQL Query: ดึงข้อมูล config ที่ notifyConfigID = 1
        const string sql = @"
            SELECT 
                notifyConfigID, confTokenKey, confChannelAccessToken, 
                confChannelSecret, confOutBoxStatus, confTimeSendSec,
                confEnableAutoSendMSG,
                imgTempFolderPath, imgPublicBaseUrl,
                imgFileRetentionMinutes, imgMaxFileSizeBytes, imgAllowedExtensions,
                imgEnableAutoResize, imgMaxWidth, imgMaxHeight,
                imgJpegQuality, imgMaxImagesPerRequest, ImageProxyBaseUrl
            FROM SYS_NogifyConfig
            WHERE notifyConfigID = @Id";

        try
        {
            _logger.LogInformation("Querying database for LINE config (ID=1)...");
            
            // ใช้ Dapper QueryFirstOrDefaultAsync ผ่าน IDbConnectionFactory
            // Dapper จะ map columns ? properties อัตโนมัติ (case-insensitive)
            var result = await _connectionFactory.QueryFirstOrDefaultAsync<NotifyConfig>(
                sql,
                new { Id = 1 } // Parameter binding
            );

            if (result == null)
            {
                _logger.LogWarning("No configuration found in SYS_NogifyConfig with notifyConfigID=1");
            }
            else
            {
                _logger.LogInformation("Configuration loaded successfully from database (TokenKey: {TokenKey})", 
                    result.TokenKey?.Substring(0, Math.Min(20, result.TokenKey.Length)) + "...");
            }

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error querying database for LINE configuration. Connection string: {ConnectionString}",
                _connectionFactory.GetType().Name);
            throw;
        }
    }

    /// <summary>
    /// Validate ข้อมูล configuration ที่ได้จากฐานข้อมูล
    /// ตรวจสอบว่าทุก field มีค่าที่ถูกต้องและครบถ้วน
    /// </summary>
    /// <param name="config">Entity ที่ต้องการ validate</param>
    /// <exception cref="ConfigurationNotFoundException">เมื่อ validation ไม่ผ่าน</exception>
    private void ValidateConfig(NotifyConfig config)
    {
        var errors = new List<string>();

        // ตรวจสอบ Required String Fields
        if (string.IsNullOrWhiteSpace(config.TokenKey))
            errors.Add("TokenKey is required");

        if (string.IsNullOrWhiteSpace(config.ChannelAccessToken))
            errors.Add("ChannelAccessToken is required");

        if (string.IsNullOrWhiteSpace(config.ChannelSecret))
            errors.Add("ChannelSecret is required");

        if (string.IsNullOrWhiteSpace(config.ImgTempFolderPath))
            errors.Add("ImgTempFolderPath is required");

        if (string.IsNullOrWhiteSpace(config.ImgPublicBaseUrl))
            errors.Add("ImgPublicBaseUrl is required");

        if (string.IsNullOrWhiteSpace(config.ImgAllowedExtensions))
            errors.Add("ImgAllowedExtensions is required");

        if (string.IsNullOrWhiteSpace(config.ImageProxyBaseUrl))
            errors.Add("ImageProxyBaseUrl is required");

        // ตรวจสอบ Numeric Range Validations
        if (config.ImgFileRetentionMinutes <= 0)
            errors.Add("ImgFileRetentionMinutes must be greater than 0");

        if (config.ImgMaxFileSizeBytes <= 0)
            errors.Add("ImgMaxFileSizeBytes must be greater than 0");

        if (config.ImgMaxWidth <= 0)
            errors.Add("ImgMaxWidth must be greater than 0");

        if (config.ImgMaxHeight <= 0)
            errors.Add("ImgMaxHeight must be greater than 0");

        if (config.ImgJpegQuality < 1 || config.ImgJpegQuality > 100)
            errors.Add("ImgJpegQuality must be between 1 and 100");

        if (config.ImgMaxImagesPerRequest <= 0)
            errors.Add("ImgMaxImagesPerRequest must be greater than 0");

        // ถ้ามี error ให้ throw exception พร้อมรายละเอียด
        if (errors.Any())
        {
            var errorMessage = $"LINE configuration validation failed: {string.Join(", ", errors)}";
            _logger.LogError(errorMessage);
            throw new ConfigurationNotFoundException(errorMessage);
        }
    }

    /// <summary>
    /// แปลง Entity (NotifyConfig) เป็น DTO (LineNotificationSettings)
    /// รวมถึงการแปลง ImgAllowedExtensions จาก CSV string ? string array
    /// </summary>
    /// <param name="config">Entity จาก database</param>
    /// <returns>DTO พร้อมใช้งาน</returns>
    private LineNotificationSettings MapToSettings(NotifyConfig config)
    {
        // แปลง ImgAllowedExtensions จาก CSV string ? string array
        // Input format: "\".jpg\", \".jpeg\",\".png\""
        // Output: [".jpg", ".jpeg", ".png"]
        var extensions = config.ImgAllowedExtensions
            .Split(',')                                    // แยกด้วย comma
            .Select(e => e.Trim().Trim('"'))               // ตัด whitespace และ quotes
            .Where(e => !string.IsNullOrWhiteSpace(e))     // กรอง empty strings
            .ToArray();

        // สร้าง DTO และ map properties จาก Entity
        return new LineNotificationSettings
        {
            // API Configuration
            TokenKey = config.TokenKey,
            ChannelAccessToken = config.ChannelAccessToken,
            ChannelSecret = config.ChannelSecret,
            ConfOutBoxStatus = config.ConfOutBoxStatus,
            ConfTimeSendSec = config.ConfTimeSendSec,
            ConfEnableAutoSendMSG = config.ConfEnableAutoSendMSG,

            // Image Upload Configuration
            ImgTempFolderPath = config.ImgTempFolderPath,
            ImgPublicBaseUrl = config.ImgPublicBaseUrl,
            ImgFileRetentionMinutes = config.ImgFileRetentionMinutes,
            ImgMaxFileSizeBytes = config.ImgMaxFileSizeBytes,
            ImgAllowedExtensions = extensions,  // ?? แปลงเป็น array แล้ว
            ImgEnableAutoResize = config.ImgEnableAutoResize,
            ImgMaxWidth = config.ImgMaxWidth,
            ImgMaxHeight = config.ImgMaxHeight,
            ImgJpegQuality = config.ImgJpegQuality,
            ImgMaxImagesPerRequest = config.ImgMaxImagesPerRequest,
            ImageProxyBaseUrl = config.ImageProxyBaseUrl
        };
    }
}

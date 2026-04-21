using Microsoft.Extensions.Options;
using WMS.Framework.Configurations;

namespace WMS.API.BackgroundServices;

/// <summary>
/// Background Service สำหรับลบไฟล์ temporary อัตโนมัติ
/// ทำงานทุก 1 นาที และลบไฟล์ที่เก่ากว่า FileRetentionMinutes
/// </summary>
public class TempFileCleanupService : BackgroundService
{
    private readonly ILogger<TempFileCleanupService> _logger;
    private readonly LineNotificationConfig _config;
    private readonly TimeSpan _checkInterval = TimeSpan.FromMinutes(1);

    public TempFileCleanupService(
        ILogger<TempFileCleanupService> logger,
        IOptions<LineNotificationConfig> config)
    {
        _logger = logger;
        _config = config.Value;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Temp File Cleanup Service started. Check interval: {Interval}", _checkInterval);

        // ตรวจสอบและสร้าง temp folder
        EnsureTempFolderExists();

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await CleanupExpiredFilesAsync();
                await Task.Delay(_checkInterval, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("Temp File Cleanup Service is stopping");
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in Temp File Cleanup Service");
                await Task.Delay(_checkInterval, stoppingToken);
            }
        }

        _logger.LogInformation("Temp File Cleanup Service stopped");
    }

    /// <summary>
    /// ตรวจสอบและสร้าง temp folder ถ้ายังไม่มี
    /// </summary>
    private void EnsureTempFolderExists()
    {
        var tempFolderPath = _config.Image.TempFolderPath;

        if (!Directory.Exists(tempFolderPath))
        {
            try
            {
                Directory.CreateDirectory(tempFolderPath);
                _logger.LogInformation("Created temp folder: {Path}", tempFolderPath);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create temp folder: {Path}", tempFolderPath);
            }
        }
    }

    /// <summary>
    /// ลบไฟล์ที่หมดอายุ
    /// </summary>
    private async Task CleanupExpiredFilesAsync()
    {
        var tempFolderPath = _config.Image.TempFolderPath;

        if (!Directory.Exists(tempFolderPath))
        {
            _logger.LogWarning("Temp folder does not exist: {Path}", tempFolderPath);
            return;
        }

        var cutoffTime = DateTime.UtcNow.AddMinutes(-_config.Image.FileRetentionMinutes);
        var directoryInfo = new DirectoryInfo(tempFolderPath);
        
        // เพิ่ม: ไฟล์ที่ไม่ควรลบ (Git placeholder files)
        var excludedFiles = new[] { ".gitignore", ".gitkeep" };
        
        var expiredFiles = directoryInfo.GetFiles()
            .Where(f => f.CreationTimeUtc < cutoffTime)
            .Where(f => !excludedFiles.Contains(f.Name.ToLowerInvariant())) // Skip git files
            .ToList();

        if (expiredFiles.Count > 0)
        {
            _logger.LogInformation("Found {Count} expired files to cleanup", expiredFiles.Count);

            foreach (var file in expiredFiles)
            {
                try
                {
                    file.Delete();
                    _logger.LogDebug("Deleted expired file: {FileName} (Age: {Age})",
                        file.Name,
                        DateTime.UtcNow - file.CreationTimeUtc);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to delete file: {FileName}", file.Name);
                }
            }
        }

        await Task.CompletedTask;
    }
}

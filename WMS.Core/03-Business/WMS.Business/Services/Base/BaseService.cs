using Microsoft.Extensions.Logging;

namespace WMS.Business.Services.Base;

/// <summary>
/// Base service class สำหรับ business logic ทั่วไป
/// ทุก service จะ inherit จาก class นี้เพื่อใช้ common functionalities
/// </summary>
/// <typeparam name="T">ประเภทของ service (ใช้สำหรับ logging)</typeparam>
public abstract class BaseService<T> where T : class
{
    /// <summary>
    /// Logger สำหรับบันทึก log ของ service
    /// </summary>
    protected readonly ILogger<T> _logger;

    /// <summary>
    /// Constructor สำหรับ BaseService
    /// </summary>
    /// <param name="logger">Logger instance จาก DI container</param>
    protected BaseService(ILogger<T> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// บันทึก log เมื่อเริ่มต้น operation
    /// </summary>
    /// <param name="operationName">ชื่อของ operation</param>
    /// <param name="parameters">พารามิเตอร์ที่ส่งเข้ามา (optional)</param>
    protected void LogOperationStart(string operationName, object? parameters = null)
    {
        if (parameters != null)
        {
            _logger.LogInformation(
                "เริ่มต้น operation: {OperationName} พร้อม parameters: {@Parameters}",
                operationName,
                parameters
            );
        }
        else
        {
            _logger.LogInformation("เริ่มต้น operation: {OperationName}", operationName);
        }
    }

    /// <summary>
    /// บันทึก log เมื่อ operation สำเร็จ
    /// </summary>
    /// <param name="operationName">ชื่อของ operation</param>
    /// <param name="result">ผลลัพธ์ของ operation (optional)</param>
    protected void LogOperationSuccess(string operationName, object? result = null)
    {
        if (result != null)
        {
            _logger.LogInformation(
                "Operation สำเร็จ: {OperationName} ผลลัพธ์: {@Result}",
                operationName,
                result
            );
        }
        else
        {
            _logger.LogInformation("Operation สำเร็จ: {OperationName}", operationName);
        }
    }

    /// <summary>
    /// บันทึก log เมื่อเกิด error
    /// </summary>
    /// <param name="operationName">ชื่อของ operation</param>
    /// <param name="exception">Exception ที่เกิดขึ้น</param>
    protected void LogOperationError(string operationName, Exception exception)
    {
        _logger.LogError(
            exception,
            "เกิด error ใน operation: {OperationName}",
            operationName
        );
    }

    /// <summary>
    /// บันทึก warning log
    /// </summary>
    /// <param name="operationName">ชื่อของ operation</param>
    /// <param name="message">ข้อความ warning</param>
    protected void LogOperationWarning(string operationName, string message)
    {
        _logger.LogWarning(
            "Warning ใน operation: {OperationName} - {Message}",
            operationName,
            message
        );
    }
}

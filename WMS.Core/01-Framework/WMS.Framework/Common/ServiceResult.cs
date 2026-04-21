namespace WMS.Framework.Common;

/// <summary>
/// Represents the result of a service operation with optional data payload.
/// แทนผลลัพธ์จากการทำงานของ Service พร้อมข้อมูล (ถ้ามี)
/// </summary>
/// <typeparam name="T">The type of data being returned. / ชนิดของข้อมูลที่จะส่งกลับ</typeparam>
/// <remarks>
/// This class provides a consistent structure for service layer responses,
/// making it easier to handle success/failure scenarios and error messages
/// across the application layers.
/// 
/// คลาสนี้ให้โครงสร้างที่สม่ำเสมอสำหรับการตอบกลับจาก Service Layer
/// ทำให้ง่ายต่อการจัดการสถานะสำเร็จ/ล้มเหลว และข้อความ Error
/// ในทุก Layer ของแอปพลิเคชัน
/// </remarks>
public class ServiceResult<T>
{
    /// <summary>
    /// Gets or sets a value indicating whether the operation was successful.
    /// รับหรือตั้งค่าว่าการทำงานสำเร็จหรือไม่
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// Gets or sets a message describing the result of the operation.
    /// รับหรือตั้งค่าข้อความอธิบายผลลัพธ์
    /// </summary>
    public string? Message { get; set; }

    /// <summary>
    /// Gets or sets the data returned by the operation.
    /// รับหรือตั้งค่าข้อมูลที่ส่งกลับ
    /// </summary>
    public T? Data { get; set; }

    /// <summary>
    /// Gets or sets a collection of error messages.
    /// รับหรือตั้งค่ารายการข้อความ Error
    /// </summary>
    public List<string>? Errors { get; set; }

    /// <summary>
    /// Gets or sets the HTTP status code associated with this result.
    /// รับหรือตั้งค่า HTTP Status Code ของผลลัพธ์นี้
    /// </summary>
    public int StatusCode { get; set; }

    /// <summary>
    /// Default constructor. Initializes with failure state.
    /// Constructor เริ่มต้น กำหนดสถานะเป็นล้มเหลว
    /// </summary>
    public ServiceResult()
    {
        Success = false;
        StatusCode = 400;
        Errors = new List<string>();
    }

    /// <summary>
    /// Creates a successful result with data.
    /// สร้างผลลัพธ์สำเร็จพร้อมข้อมูล
    /// </summary>
    public static ServiceResult<T> SuccessResult(T data, string message = "Operation completed successfully", int statusCode = 200)
    {
        return new ServiceResult<T>
        {
            Success = true,
            Data = data,
            Message = message,
            StatusCode = statusCode,
            Errors = null
        };
    }

    /// <summary>
    /// Creates a successful result without data.
    /// สร้างผลลัพธ์สำเร็จโดยไม่มีข้อมูล
    /// </summary>
    public static ServiceResult<T> SuccessResult(string message = "Operation completed successfully", int statusCode = 200)
    {
        return new ServiceResult<T>
        {
            Success = true,
            Data = default,
            Message = message,
            StatusCode = statusCode,
            Errors = null
        };
    }

    /// <summary>
    /// Creates a failure result with a message.
    /// สร้างผลลัพธ์ล้มเหลวพร้อมข้อความ
    /// </summary>
    public static ServiceResult<T> FailureResult(string message, int statusCode = 400)
    {
        return new ServiceResult<T>
        {
            Success = false,
            Message = message,
            StatusCode = statusCode,
            Errors = new List<string> { message }
        };
    }

    /// <summary>
    /// Creates a failure result with multiple errors.
    /// สร้างผลลัพธ์ล้มเหลวพร้อม Error หลายตัว
    /// </summary>
    public static ServiceResult<T> FailureResult(List<string> errors, string message = "Operation failed", int statusCode = 400)
    {
        return new ServiceResult<T>
        {
            Success = false,
            Message = message,
            StatusCode = statusCode,
            Errors = errors
        };
    }

    /// <summary>
    /// Creates a not found result (404).
    /// สร้างผลลัพธ์ไม่พบข้อมูล (404)
    /// </summary>
    public static ServiceResult<T> NotFoundResult(string entityName, object identifier)
    {
        return new ServiceResult<T>
        {
            Success = false,
            Message = $"{entityName} with identifier '{identifier}' was not found.",
            StatusCode = 404,
            Errors = new List<string> { $"{entityName} not found" }
        };
    }

    /// <summary>
    /// Creates a validation failure result.
    /// สร้างผลลัพธ์ที่ Validation ผิดพลาด
    /// </summary>
    public static ServiceResult<T> ValidationFailureResult(Dictionary<string, string> validationErrors)
    {
        var errors = validationErrors.Select(kvp => $"{kvp.Key}: {kvp.Value}").ToList();
        return new ServiceResult<T>
        {
            Success = false,
            Message = "Validation failed",
            StatusCode = 400,
            Errors = errors
        };
    }
}

/// <summary>
/// Non-generic service result for operations without data.
/// ServiceResult แบบไม่มี Generic สำหรับการทำงานที่ไม่มีข้อมูลส่งกลับ
/// </summary>
public class ServiceResult : ServiceResult<object>
{
    /// <summary>
    /// Creates a successful result.
    /// สร้างผลลัพธ์สำเร็จ
    /// </summary>
    public static new ServiceResult SuccessResult(string message = "Operation completed successfully", int statusCode = 200)
    {
        return new ServiceResult
        {
            Success = true,
            Message = message,
            StatusCode = statusCode
        };
    }

    /// <summary>
    /// Creates a failure result.
    /// สร้างผลลัพธ์ล้มเหลว
    /// </summary>
    public static new ServiceResult FailureResult(string message, int statusCode = 400)
    {
        return new ServiceResult
        {
            Success = false,
            Message = message,
            StatusCode = statusCode,
            Errors = new List<string> { message }
        };
    }
}

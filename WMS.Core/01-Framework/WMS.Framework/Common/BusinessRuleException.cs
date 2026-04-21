namespace WMS.Framework.Common;

/// <summary>
/// Exception thrown when a business rule is violated.
/// Exception ที่โยนทิ้งเมื่อมีการละเมิดกฎทางธุรกิจ
/// </summary>
public class BusinessRuleException : Exception
{
    /// <summary>
    /// Gets the name of the business rule that was violated.
    /// รับชื่อของกฎทางธุรกิจที่ถูกละเมิด
    /// </summary>
    public string RuleName { get; }
    
    /// <summary>
    /// Gets additional details about the violation.
    /// รับรายละเอียดเพิ่มเติมเกี่ยวกับการละเมิด
    /// </summary>
    public Dictionary<string, object>? Details { get; }

    /// <summary>
    /// Initializes a new instance with a message.
    /// สร้าง Instance ใหม่พร้อมข้อความ
    /// </summary>
    public BusinessRuleException(string message) : base(message)
    {
        RuleName = "BusinessRule";
        Details = null;
    }

    /// <summary>
    /// Initializes a new instance with a rule name and message.
    /// สร้าง Instance ใหม่พร้อมชื่อกฎและข้อความ
    /// </summary>
    public BusinessRuleException(string ruleName, string message) : base(message)
    {
        RuleName = ruleName;
        Details = null;
    }

    /// <summary>
    /// Initializes a new instance with rule name, message, and details.
    /// สร้าง Instance ใหม่พร้อมชื่อกฎ ข้อความ และรายละเอียด
    /// </summary>
    public BusinessRuleException(string ruleName, string message, Dictionary<string, object> details) 
        : base(message)
    {
        RuleName = ruleName;
        Details = details;
    }

    /// <summary>
    /// Initializes a new instance with a message and inner exception.
    /// สร้าง Instance ใหม่พร้อมข้อความและ Inner Exception
    /// </summary>
    public BusinessRuleException(string message, Exception innerException) 
        : base(message, innerException)
    {
        RuleName = "BusinessRule";
        Details = null;
    }
}

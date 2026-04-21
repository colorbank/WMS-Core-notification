using System.Security.Cryptography;
using System.Text;

namespace WMS.Framework.Helpers;

/// <summary>
/// Helper class สำหรับตรวจสอบ LINE webhook signature
/// ใช้ HMAC-SHA256 เพื่อยืนยันว่า request มาจาก LINE จริง
/// </summary>
public static class LineSignatureValidator
{
    /// <summary>
    /// ตรวจสอบ signature จาก LINE webhook
    /// </summary>
    /// <param name="channelSecret">LINE Channel Secret</param>
    /// <param name="requestBody">Request body (JSON string)</param>
    /// <param name="signature">X-Line-Signature header value</param>
    /// <returns>true ถ้า signature ถูกต้อง</returns>
    public static bool Validate(string channelSecret, string requestBody, string signature)
    {
        if (string.IsNullOrEmpty(channelSecret) ||
            string.IsNullOrEmpty(requestBody) ||
            string.IsNullOrEmpty(signature))
        {
            return false;
        }

        try
        {
            // คำนวณ HMAC-SHA256 signature
            var keyBytes = Encoding.UTF8.GetBytes(channelSecret);
            var bodyBytes = Encoding.UTF8.GetBytes(requestBody);

            using var hmac = new HMACSHA256(keyBytes);
            var hash = hmac.ComputeHash(bodyBytes);

            // แปลงเป็น Base64 string
            var computedSignature = Convert.ToBase64String(hash);

            // เปรียบเทียบกับ signature ที่ได้รับ
            return signature.Equals(computedSignature, StringComparison.Ordinal);
        }
        catch
        {
            return false;
        }
    }
}

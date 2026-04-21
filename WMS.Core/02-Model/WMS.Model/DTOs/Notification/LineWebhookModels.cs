using System.Text.Json.Serialization;

namespace WMS.Model.DTOs.Notification;

/// <summary>
/// Models สำหรับ LINE Webhook Events
/// Reference: https://developers.line.biz/en/reference/messaging-api/#webhook-event-objects
/// </summary>

/// <summary>
/// Root webhook request object
/// </summary>
public class LineWebhookRequest
{
    [JsonPropertyName("destination")]
    public string Destination { get; set; } = string.Empty;

    [JsonPropertyName("events")]
    public List<LineWebhookEvent> Events { get; set; } = new();
}

/// <summary>
/// Webhook event object
/// </summary>
public class LineWebhookEvent
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    [JsonPropertyName("timestamp")]
    public long Timestamp { get; set; }

    [JsonPropertyName("source")]
    public LineEventSource Source { get; set; } = new();

    [JsonPropertyName("replyToken")]
    public string? ReplyToken { get; set; }

    [JsonPropertyName("message")]
    public LineMessage? Message { get; set; }
}

/// <summary>
/// Event source (user, group, room)
/// </summary>
public class LineEventSource
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    [JsonPropertyName("userId")]
    public string? UserId { get; set; }

    [JsonPropertyName("groupId")]
    public string? GroupId { get; set; }

    [JsonPropertyName("roomId")]
    public string? RoomId { get; set; }
}

/// <summary>
/// Message object
/// </summary>
public class LineMessage
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    [JsonPropertyName("text")]
    public string? Text { get; set; }
}

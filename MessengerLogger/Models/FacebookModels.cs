using System.Text.Json.Serialization;

namespace MessengerLogger.Models;

// ── Top-level webhook envelope ───────────────────────────────────────────────

public class FacebookWebhookPayload
{
    [JsonPropertyName("object")]
    public string Object { get; set; } = string.Empty;

    [JsonPropertyName("entry")]
    public List<FacebookEntry> Entry { get; set; } = new();
}

public class FacebookEntry
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("time")]
    public long Time { get; set; }

    [JsonPropertyName("messaging")]
    public List<FacebookMessaging> Messaging { get; set; } = new();
}

public class FacebookMessaging
{
    [JsonPropertyName("sender")]
    public FacebookSender Sender { get; set; } = new();

    [JsonPropertyName("recipient")]
    public FacebookRecipient Recipient { get; set; } = new();

    [JsonPropertyName("timestamp")]
    public long Timestamp { get; set; }

    [JsonPropertyName("message")]
    public FacebookMessage? Message { get; set; }

    [JsonPropertyName("reaction")]
    public FacebookReaction? Reaction { get; set; }
}

public class FacebookSender
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;
}

public class FacebookRecipient
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;
}

public class FacebookMessage
{
    [JsonPropertyName("mid")]
    public string Mid { get; set; } = string.Empty;

    [JsonPropertyName("text")]
    public string? Text { get; set; }

    [JsonPropertyName("attachments")]
    public List<FacebookAttachment>? Attachments { get; set; }

    [JsonPropertyName("reply_to")]
    public FacebookReplyTo? ReplyTo { get; set; }
}

public class FacebookReplyTo
{
    [JsonPropertyName("mid")]
    public string? Mid { get; set; }
}

public class FacebookReaction
{
    [JsonPropertyName("mid")]
    public string Mid { get; set; } = string.Empty;

    [JsonPropertyName("action")]
    public string Action { get; set; } = string.Empty;

    [JsonPropertyName("emoji")]
    public string Emoji { get; set; } = string.Empty;
}

public class FacebookAttachment
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    [JsonPropertyName("payload")]
    public FacebookAttachmentPayload? Payload { get; set; }
}

public class FacebookAttachmentPayload
{
    [JsonPropertyName("url")]
    public string? Url { get; set; }
}

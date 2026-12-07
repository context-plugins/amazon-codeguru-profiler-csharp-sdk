using System.Text.Json.Serialization;
using AmazonCodeguruProfiler.Core.Models;

namespace AmazonCodeguruProfiler.Models;

public record RemoveNotificationChannelResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("notificationConfiguration")]
    public NotificationConfiguration? NotificationConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

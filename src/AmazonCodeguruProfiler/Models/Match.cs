using System.Text.Json.Serialization;
using AmazonCodeguruProfiler.Core.Models;

namespace AmazonCodeguruProfiler.Models;

public record Match
{
    /// <summary>
    /// The target frame that triggered a match.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetFramesIndex")]
    public int? TargetFramesIndex { get; init; }

    /// <summary>
    /// The location in the profiling graph that contains a recommendation found during analysis.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("frameAddress")]
    public string? FrameAddress { get; init; }

    /// <summary>
    /// The value in the profile data that exceeded the recommendation threshold.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thresholdBreachValue")]
    public double? ThresholdBreachValue { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

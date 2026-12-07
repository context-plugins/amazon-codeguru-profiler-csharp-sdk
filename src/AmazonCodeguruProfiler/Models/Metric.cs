using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodeguruProfiler.Core.Extensions;
using AmazonCodeguruProfiler.Core.Models;

namespace AmazonCodeguruProfiler.Models;

public record Metric
{
    /// <summary>
    /// The name of the method that appears as a frame in any stack in a profile.
    /// </summary>
    [JsonPropertyName("frameName")]
    public required string FrameName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A type that specifies how a metric for a frame is analyzed. The supported value AggregatedRelativeTotalTime is an aggregation of the metric value for one frame that is calculated across the occurences of all frames in a profile.
    /// </summary>
    [JsonPropertyName("type")]
    public required string Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of application runtime thread states that is used to calculate the metric value for the frame.
    /// </summary>
    [JsonPropertyName("threadStates")]
    public required IReadOnlyList<string> ThreadStates
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Metric? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FrameName.ValueEquals(other.FrameName)
            && Type.ValueEquals(other.Type)
            && ThreadStates.ValueEquals(other.ThreadStates)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FrameName);
        hash.AddValue(Type);
        hash.AddValue(ThreadStates);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

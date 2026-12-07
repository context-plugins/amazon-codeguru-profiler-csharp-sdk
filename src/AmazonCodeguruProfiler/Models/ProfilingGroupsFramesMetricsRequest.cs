using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodeguruProfiler.Core.Extensions;
using AmazonCodeguruProfiler.Core.Models;

namespace AmazonCodeguruProfiler.Models;

public record ProfilingGroupsFramesMetricsRequest
{
    /// <summary>
    /// The details of the metrics that are used to request a time series of values. The metric includes the name of the frame, the aggregation type to calculate the metric value for the frame, and the thread states to use to get the count for the metric value of the frame.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("frameMetrics")]
    public IReadOnlyList<FrameMetric>? FrameMetrics { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ProfilingGroupsFramesMetricsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FrameMetrics.ValueEquals(other.FrameMetrics)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FrameMetrics);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonCodeguruProfiler.Core.Extensions;
using AmazonCodeguruProfiler.Core.Models;

namespace AmazonCodeguruProfiler.Models;

public record BatchGetFrameMetricDataResponse
{
    /// <summary>
    /// The start time of the time period for the returned time series values. This is specified using the ISO 8601 format. For example, 2020-06-01T13:15:02.001Z represents 1 millisecond past June 1, 2020 1:15:02 PM UTC.
    /// </summary>
    [JsonPropertyName("startTime")]
    public required DateTimeOffset StartTime { get; init; }

    /// <summary>
    /// The end time of the time period for the returned time series values. This is specified using the ISO 8601 format. For example, 2020-06-01T13:15:02.001Z represents 1 millisecond past June 1, 2020 1:15:02 PM UTC.
    /// </summary>
    [JsonPropertyName("endTime")]
    public required DateTimeOffset EndTime { get; init; }

    /// <summary>
    /// Resolution or granularity of the profile data used to generate the time series. This is the value used to jump through time steps in a time series. There are 3 valid values. P1D — 1 day PT1H — 1 hour PT5M — 5 minutes
    /// </summary>
    [JsonPropertyName("resolution")]
    public required string Resolution
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// List of instances, or time steps, in the time series. For example, if the period is one day (PT24H)), and the resolution is five minutes (PT5M), then there are 288 endTimes in the list that are each five minutes appart.
    /// </summary>
    [JsonPropertyName("endTimes")]
    public required IReadOnlyList<TimestampStructure> EndTimes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// List of instances which remained unprocessed. This will create a missing time step in the list of end times.
    /// </summary>
    [JsonPropertyName("unprocessedEndTimes")]
    public required IReadOnlyDictionary<string, JsonElement> UnprocessedEndTimes
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// Details of the metrics to request a time series of values. The metric includes the name of the frame, the aggregation type to calculate the metric value for the frame, and the thread states to use to get the count for the metric value of the frame.
    /// </summary>
    [JsonPropertyName("frameMetricData")]
    public required IReadOnlyList<FrameMetricDatum> FrameMetricData
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchGetFrameMetricDataResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return StartTime.ValueEquals(other.StartTime)
            && EndTime.ValueEquals(other.EndTime)
            && Resolution.ValueEquals(other.Resolution)
            && EndTimes.ValueEquals(other.EndTimes)
            && UnprocessedEndTimes.ValueEquals(other.UnprocessedEndTimes)
            && FrameMetricData.ValueEquals(other.FrameMetricData)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(StartTime);
        hash.AddValue(EndTime);
        hash.AddValue(Resolution);
        hash.AddValue(EndTimes);
        hash.AddValue(UnprocessedEndTimes);
        hash.AddValue(FrameMetricData);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

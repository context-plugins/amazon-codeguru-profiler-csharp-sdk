using System;
using AmazonCodeguruProfiler.Models;

namespace AmazonCodeguruProfiler.Requests.ProfilingGroups;

/// <summary>
/// The inputs of the BatchGetFrameMetricData operation.
/// </summary>
public sealed record BatchGetFrameMetricDataRequest
{
    /// <summary>
    /// The name of the profiling group associated with the the frame metrics used to return the time series values.
    /// </summary>
    public required string ProfilingGroupName { get; init; }

    /// <summary>
    /// The start time of the time period for the frame metrics used to return the time series values. This is specified using the ISO 8601 format. For example, 2020-06-01T13:15:02.001Z represents 1 millisecond past June 1, 2020 1:15:02 PM UTC.
    /// </summary>
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>
    /// The end time of the time period for the returned time series values. This is specified using the ISO 8601 format. For example, 2020-06-01T13:15:02.001Z represents 1 millisecond past June 1, 2020 1:15:02 PM UTC.
    /// </summary>
    public DateTimeOffset? EndTime { get; init; }

    /// <summary>
    /// The duration of the frame metrics used to return the time series values. Specify using the ISO 8601 format. The maximum period duration is one day (PT24H or P1D).
    /// </summary>
    public string? Period { get; init; }

    /// <summary>
    /// The requested resolution of time steps for the returned time series of values. If the requested target resolution is not available due to data not being retained we provide a best effort result by falling back to the most granular available resolution after the target resolution. There are 3 valid values. P1D — 1 day PT1H — 1 hour PT5M — 5 minutes
    /// </summary>
    public string? TargetResolution { get; init; }

    public ProfilingGroupsFramesMetricsRequest? Body { get; init; }
}

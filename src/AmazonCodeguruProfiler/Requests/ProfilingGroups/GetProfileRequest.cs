using System;

namespace AmazonCodeguruProfiler.Requests.ProfilingGroups;

/// <summary>
/// The inputs of the GetProfile operation.
/// </summary>
public sealed record GetProfileRequest
{
    /// <summary>
    /// The name of the profiling group to get.
    /// </summary>
    public required string ProfilingGroupName { get; init; }

    /// <summary>
    /// The start time of the profile to get. Specify using the ISO 8601 format. For example, 2020-06-01T13:15:02.001Z represents 1 millisecond past June 1, 2020 1:15:02 PM UTC. If you specify startTime, then you must also specify period or endTime, but not both.
    /// </summary>
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>
    /// Used with startTime or endTime to specify the time range for the returned aggregated profile. Specify using the ISO 8601 format. For example, P1DT1H1M1S. To get the latest aggregated profile, specify only period.
    /// </summary>
    public string? Period { get; init; }

    /// <summary>
    /// The end time of the requested profile. Specify using the ISO 8601 format. For example, 2020-06-01T13:15:02.001Z represents 1 millisecond past June 1, 2020 1:15:02 PM UTC. If you specify endTime, then you must also specify period or startTime, but not both.
    /// </summary>
    public DateTimeOffset? EndTime { get; init; }

    /// <summary>
    /// The maximum depth of the stacks in the code that is represented in the aggregated profile. For example, if CodeGuru Profiler finds a method A, which calls method B, which calls method C, which calls method D, then the depth is 4. If the maxDepth is set to 2, then the aggregated profile contains representations of methods A and B.
    /// </summary>
    public int? MaxDepth { get; init; }

    /// <summary>
    /// The format of the returned profiling data. The format maps to the Accept and Content-Type headers of the HTTP request. You can specify one of the following: or the default . application/json — standard JSON format application/x-amzn-ion — the Amazon Ion data format. For more information, see Amazon Ion.
    /// </summary>
    public string? Accept { get; init; }
}

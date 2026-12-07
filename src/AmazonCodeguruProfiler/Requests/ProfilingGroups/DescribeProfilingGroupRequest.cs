namespace AmazonCodeguruProfiler.Requests.ProfilingGroups;

/// <summary>
/// The inputs of the DescribeProfilingGroup operation.
/// </summary>
public sealed record DescribeProfilingGroupRequest
{
    /// <summary>
    /// The name of the profiling group to get information about.
    /// </summary>
    public required string ProfilingGroupName { get; init; }
}

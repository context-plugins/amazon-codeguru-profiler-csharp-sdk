namespace AmazonCodeguruProfiler.Requests.ProfilingGroups;

/// <summary>
/// The inputs of the DeleteProfilingGroup operation.
/// </summary>
public sealed record DeleteProfilingGroupRequest
{
    /// <summary>
    /// The name of the profiling group to delete.
    /// </summary>
    public required string ProfilingGroupName { get; init; }
}

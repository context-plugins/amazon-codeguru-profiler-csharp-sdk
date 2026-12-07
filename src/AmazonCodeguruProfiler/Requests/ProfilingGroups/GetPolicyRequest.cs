namespace AmazonCodeguruProfiler.Requests.ProfilingGroups;

/// <summary>
/// The inputs of the GetPolicy operation.
/// </summary>
public sealed record GetPolicyRequest
{
    /// <summary>
    /// The name of the profiling group.
    /// </summary>
    public required string ProfilingGroupName { get; init; }
}

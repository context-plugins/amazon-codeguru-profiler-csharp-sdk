using AmazonCodeguruProfiler.Models;

namespace AmazonCodeguruProfiler.Requests.ProfilingGroups;

/// <summary>
/// The inputs of the UpdateProfilingGroup operation.
/// </summary>
public sealed record UpdateProfilingGroupRequest
{
    /// <summary>
    /// The name of the profiling group to update.
    /// </summary>
    public required string ProfilingGroupName { get; init; }

    public ProfilingGroupsRequestUpdateProfilingGroup? Body { get; init; }
}

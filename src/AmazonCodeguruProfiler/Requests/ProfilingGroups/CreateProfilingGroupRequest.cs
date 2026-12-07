using AmazonCodeguruProfiler.Models;

namespace AmazonCodeguruProfiler.Requests.ProfilingGroups;

/// <summary>
/// The inputs of the CreateProfilingGroup operation.
/// </summary>
public sealed record CreateProfilingGroupRequest
{
    /// <summary>
    /// Amazon CodeGuru Profiler uses this universally unique identifier (UUID) to prevent the accidental creation of duplicate profiling groups if there are failures and retries.
    /// </summary>
    public required string ClientToken { get; init; }

    public ProfilingGroupsRequest? Body { get; init; }
}

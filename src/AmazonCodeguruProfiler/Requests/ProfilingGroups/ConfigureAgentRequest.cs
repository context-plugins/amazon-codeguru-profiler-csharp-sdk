using AmazonCodeguruProfiler.Models;

namespace AmazonCodeguruProfiler.Requests.ProfilingGroups;

/// <summary>
/// The inputs of the ConfigureAgent operation.
/// </summary>
public sealed record ConfigureAgentRequest
{
    /// <summary>
    /// The name of the profiling group for which the configured agent is collecting profiling data.
    /// </summary>
    public required string ProfilingGroupName { get; init; }

    public ProfilingGroupsConfigureAgentRequest? Body { get; init; }
}

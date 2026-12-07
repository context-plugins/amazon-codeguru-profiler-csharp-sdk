using AmazonCodeguruProfiler.Models;

namespace AmazonCodeguruProfiler.Requests.ProfilingGroups;

/// <summary>
/// The inputs of the PutPermission operation.
/// </summary>
public sealed record PutPermissionRequest
{
    /// <summary>
    /// The name of the profiling group to grant access to.
    /// </summary>
    public required string ProfilingGroupName { get; init; }

    /// <summary>
    /// Specifies an action group that contains permissions to add to a profiling group resource. One action group is supported, agentPermissions, which grants permission to perform actions required by the profiling agent, ConfigureAgent and PostAgentProfile permissions.
    /// </summary>
    public required string ActionGroup { get; init; }

    public ProfilingGroupsPolicyRequest? Body { get; init; }
}

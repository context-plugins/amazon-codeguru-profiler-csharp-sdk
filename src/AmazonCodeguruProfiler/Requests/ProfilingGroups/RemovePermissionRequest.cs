namespace AmazonCodeguruProfiler.Requests.ProfilingGroups;

/// <summary>
/// The inputs of the RemovePermission operation.
/// </summary>
public sealed record RemovePermissionRequest
{
    /// <summary>
    /// The name of the profiling group.
    /// </summary>
    public required string ProfilingGroupName { get; init; }

    /// <summary>
    /// Specifies an action group that contains the permissions to remove from a profiling group's resource-based policy. One action group is supported, agentPermissions, which grants ConfigureAgent and PostAgentProfile permissions.
    /// </summary>
    public required string ActionGroup { get; init; }

    /// <summary>
    /// A universally unique identifier (UUID) for the revision of the resource-based policy from which you want to remove permissions.
    /// </summary>
    public required string RevisionId { get; init; }
}

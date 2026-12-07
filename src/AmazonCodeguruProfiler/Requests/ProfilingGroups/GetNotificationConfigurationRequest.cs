namespace AmazonCodeguruProfiler.Requests.ProfilingGroups;

/// <summary>
/// The inputs of the GetNotificationConfiguration operation.
/// </summary>
public sealed record GetNotificationConfigurationRequest
{
    /// <summary>
    /// The name of the profiling group we want to get the notification configuration for.
    /// </summary>
    public required string ProfilingGroupName { get; init; }
}

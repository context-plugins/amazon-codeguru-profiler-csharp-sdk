using AmazonCodeguruProfiler.Models;

namespace AmazonCodeguruProfiler.Requests.ProfilingGroups;

/// <summary>
/// The inputs of the AddNotificationChannels operation.
/// </summary>
public sealed record AddNotificationChannelsRequest
{
    /// <summary>
    /// The name of the profiling group that we are setting up notifications for.
    /// </summary>
    public required string ProfilingGroupName { get; init; }

    public ProfilingGroupsNotificationConfigurationRequest? Body { get; init; }
}

namespace AmazonCodeguruProfiler.Requests.ProfilingGroups;

/// <summary>
/// The inputs of the RemoveNotificationChannel operation.
/// </summary>
public sealed record RemoveNotificationChannelRequest
{
    /// <summary>
    /// The name of the profiling group we want to change notification configuration for.
    /// </summary>
    public required string ProfilingGroupName { get; init; }

    /// <summary>
    /// The id of the channel that we want to stop receiving notifications.
    /// </summary>
    public required string ChannelId { get; init; }
}

namespace AmazonCodeguruProfiler.Requests.ProfilingGroups;

/// <summary>
/// The inputs of the PostAgentProfile operation.
/// </summary>
public sealed record PostAgentProfileRequest
{
    /// <summary>
    /// The name of the profiling group with the aggregated profile that receives the submitted profiling data.
    /// </summary>
    public required string ProfilingGroupName { get; init; }

    /// <summary>
    /// Amazon CodeGuru Profiler uses this universally unique identifier (UUID) to prevent the accidental submission of duplicate profiling data if there are failures and retries.
    /// </summary>
    public string? ProfileToken { get; init; }

    public string? Body { get; init; }
}

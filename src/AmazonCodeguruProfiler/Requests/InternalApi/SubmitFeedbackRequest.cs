using AmazonCodeguruProfiler.Models;

namespace AmazonCodeguruProfiler.Requests.InternalApi;

/// <summary>
/// The inputs of the SubmitFeedback operation.
/// </summary>
public sealed record SubmitFeedbackRequest
{
    /// <summary>
    /// The name of the profiling group that is associated with the analysis data.
    /// </summary>
    public required string ProfilingGroupName { get; init; }

    /// <summary>
    /// The universally unique identifier (UUID) of the AnomalyInstance object that is included in the analysis data.
    /// </summary>
    public required string AnomalyInstanceId { get; init; }

    public InternalProfilingGroupsAnomaliesFeedbackRequest? Body { get; init; }
}

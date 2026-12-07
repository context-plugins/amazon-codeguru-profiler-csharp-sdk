using System;

namespace AmazonCodeguruProfiler.Requests.InternalApi;

/// <summary>
/// The inputs of the GetRecommendations operation.
/// </summary>
public sealed record GetRecommendationsRequest
{
    /// <summary>
    /// The name of the profiling group to get analysis data about.
    /// </summary>
    public required string ProfilingGroupName { get; init; }

    /// <summary>
    /// The end time of the profile to get analysis data about. You must specify startTime and endTime. This is specified using the ISO 8601 format. For example, 2020-06-01T13:15:02.001Z represents 1 millisecond past June 1, 2020 1:15:02 PM UTC.
    /// </summary>
    public required DateTimeOffset StartTime { get; init; }

    /// <summary>
    /// The start time of the profile to get analysis data about. You must specify startTime and endTime. This is specified using the ISO 8601 format. For example, 2020-06-01T13:15:02.001Z represents 1 millisecond past June 1, 2020 1:15:02 PM UTC.
    /// </summary>
    public required DateTimeOffset EndTime { get; init; }

    /// <summary>
    /// The language used to provide analysis. Specify using a string that is one of the following BCP 47 language codes. de-DE - German, Germany en-GB - English, United Kingdom en-US - English, United States es-ES - Spanish, Spain fr-FR - French, France it-IT - Italian, Italy ja-JP - Japanese, Japan ko-KR - Korean, Republic of Korea pt-BR - Portugese, Brazil zh-CN - Chinese, China zh-TW - Chinese, Taiwan
    /// </summary>
    public string? Locale { get; init; }
}

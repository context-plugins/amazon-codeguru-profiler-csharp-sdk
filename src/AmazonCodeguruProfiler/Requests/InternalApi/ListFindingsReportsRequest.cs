using System;

namespace AmazonCodeguruProfiler.Requests.InternalApi;

/// <summary>
/// The inputs of the ListFindingsReports operation.
/// </summary>
public sealed record ListFindingsReportsRequest
{
    /// <summary>
    /// The name of the profiling group from which to search for analysis data.
    /// </summary>
    public required string ProfilingGroupName { get; init; }

    /// <summary>
    /// The start time of the profile to get analysis data about. You must specify startTime and endTime. This is specified using the ISO 8601 format. For example, 2020-06-01T13:15:02.001Z represents 1 millisecond past June 1, 2020 1:15:02 PM UTC.
    /// </summary>
    public required DateTimeOffset StartTime { get; init; }

    /// <summary>
    /// The end time of the profile to get analysis data about. You must specify startTime and endTime. This is specified using the ISO 8601 format. For example, 2020-06-01T13:15:02.001Z represents 1 millisecond past June 1, 2020 1:15:02 PM UTC.
    /// </summary>
    public required DateTimeOffset EndTime { get; init; }

    /// <summary>
    /// The nextToken value returned from a previous paginated ListFindingsReportsRequest request where maxResults was used and the results exceeded the value of that parameter. Pagination continues from the end of the previous results that returned the nextToken value. This token should be treated as an opaque identifier that is only used to retrieve the next items in a list and not for other programmatic purposes.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of report results returned by ListFindingsReports in paginated output. When this parameter is used, ListFindingsReports only returns maxResults results in a single page along with a nextToken response element. The remaining results of the initial request can be seen by sending another ListFindingsReports request with the returned nextToken value.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// A Boolean value indicating whether to only return reports from daily profiles. If set to True, only analysis data from daily profiles is returned. If set to False, analysis data is returned from smaller time windows (for example, one hour).
    /// </summary>
    public bool? DailyReportsOnly { get; init; }
}

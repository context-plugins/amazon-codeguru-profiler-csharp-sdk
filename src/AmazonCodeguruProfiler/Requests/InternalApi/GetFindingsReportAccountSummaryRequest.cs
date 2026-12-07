namespace AmazonCodeguruProfiler.Requests.InternalApi;

/// <summary>
/// The inputs of the GetFindingsReportAccountSummary operation.
/// </summary>
public sealed record GetFindingsReportAccountSummaryRequest
{
    /// <summary>
    /// The nextToken value returned from a previous paginated GetFindingsReportAccountSummary request where maxResults was used and the results exceeded the value of that parameter. Pagination continues from the end of the previous results that returned the nextToken value. This token should be treated as an opaque identifier that is only used to retrieve the next items in a list and not for other programmatic purposes.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results returned by GetFindingsReportAccountSummary in paginated output. When this parameter is used, GetFindingsReportAccountSummary only returns maxResults results in a single page along with a nextToken response element. The remaining results of the initial request can be seen by sending another GetFindingsReportAccountSummary request with the returned nextToken value.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// A Boolean value indicating whether to only return reports from daily profiles. If set to True, only analysis data from daily profiles is returned. If set to False, analysis data is returned from smaller time windows (for example, one hour).
    /// </summary>
    public bool? DailyReportsOnly { get; init; }
}

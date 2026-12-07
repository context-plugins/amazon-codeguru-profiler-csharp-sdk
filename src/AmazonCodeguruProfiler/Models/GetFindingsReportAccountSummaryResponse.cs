using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodeguruProfiler.Core.Extensions;
using AmazonCodeguruProfiler.Core.Models;

namespace AmazonCodeguruProfiler.Models;

public record GetFindingsReportAccountSummaryResponse
{
    /// <summary>
    /// The return list of FindingsReportSummary objects taht contain summaries of analysis results for all profiling groups in your AWS account.
    /// </summary>
    [JsonPropertyName("reportSummaries")]
    public required IReadOnlyList<FindingsReportSummary> ReportSummaries
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The nextToken value to include in a future GetFindingsReportAccountSummary request. When the results of a GetFindingsReportAccountSummary request exceed maxResults, this value can be used to retrieve the next page of results. This value is null when there are no more results to return.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetFindingsReportAccountSummaryResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ReportSummaries.ValueEquals(other.ReportSummaries)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ReportSummaries);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

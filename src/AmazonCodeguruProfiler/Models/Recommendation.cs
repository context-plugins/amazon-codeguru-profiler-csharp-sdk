using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodeguruProfiler.Core.Extensions;
using AmazonCodeguruProfiler.Core.Models;

namespace AmazonCodeguruProfiler.Models;

public record Recommendation
{
    /// <summary>
    /// How many different places in the profile graph triggered a match.
    /// </summary>
    [JsonPropertyName("allMatchesCount")]
    public required int AllMatchesCount { get; init; }

    /// <summary>
    /// How much of the total sample count is potentially affected.
    /// </summary>
    [JsonPropertyName("allMatchesSum")]
    public required double AllMatchesSum { get; init; }

    [JsonPropertyName("pattern")]
    public required Pattern Pattern
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// List of the matches with most impact.
    /// </summary>
    [JsonPropertyName("topMatches")]
    public required IReadOnlyList<Match> TopMatches
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The start time of the profile that was used by this analysis. This is specified using the ISO 8601 format. For example, 2020-06-01T13:15:02.001Z represents 1 millisecond past June 1, 2020 1:15:02 PM UTC.
    /// </summary>
    [JsonPropertyName("startTime")]
    public required DateTimeOffset StartTime { get; init; }

    /// <summary>
    /// End time of the profile that was used by this analysis. This is specified using the ISO 8601 format. For example, 2020-06-01T13:15:02.001Z represents 1 millisecond past June 1, 2020 1:15:02 PM UTC.
    /// </summary>
    [JsonPropertyName("endTime")]
    public required DateTimeOffset EndTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Recommendation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AllMatchesCount.ValueEquals(other.AllMatchesCount)
            && AllMatchesSum.ValueEquals(other.AllMatchesSum)
            && Pattern.ValueEquals(other.Pattern)
            && TopMatches.ValueEquals(other.TopMatches)
            && StartTime.ValueEquals(other.StartTime)
            && EndTime.ValueEquals(other.EndTime)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AllMatchesCount);
        hash.AddValue(AllMatchesSum);
        hash.AddValue(Pattern);
        hash.AddValue(TopMatches);
        hash.AddValue(StartTime);
        hash.AddValue(EndTime);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

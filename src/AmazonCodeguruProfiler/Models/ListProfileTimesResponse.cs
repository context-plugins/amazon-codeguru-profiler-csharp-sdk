using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodeguruProfiler.Core.Extensions;
using AmazonCodeguruProfiler.Core.Models;

namespace AmazonCodeguruProfiler.Models;

public record ListProfileTimesResponse
{
    /// <summary>
    /// The list of start times of the available profiles for the aggregation period in the specified time range.
    /// </summary>
    [JsonPropertyName("profileTimes")]
    public required IReadOnlyList<ProfileTime> ProfileTimes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The nextToken value to include in a future ListProfileTimes request. When the results of a ListProfileTimes request exceed maxResults, this value can be used to retrieve the next page of results. This value is null when there are no more results to return.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListProfileTimesResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ProfileTimes.ValueEquals(other.ProfileTimes)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ProfileTimes);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

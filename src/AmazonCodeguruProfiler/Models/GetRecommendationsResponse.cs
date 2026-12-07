using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodeguruProfiler.Core.Extensions;
using AmazonCodeguruProfiler.Core.Models;

namespace AmazonCodeguruProfiler.Models;

public record GetRecommendationsResponse
{
    /// <summary>
    /// The name of the profiling group the analysis data is about.
    /// </summary>
    [JsonPropertyName("profilingGroupName")]
    public required string ProfilingGroupName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The start time of the profile the analysis data is about. This is specified using the ISO 8601 format. For example, 2020-06-01T13:15:02.001Z represents 1 millisecond past June 1, 2020 1:15:02 PM UTC.
    /// </summary>
    [JsonPropertyName("profileStartTime")]
    public required DateTimeOffset ProfileStartTime { get; init; }

    /// <summary>
    /// The end time of the profile the analysis data is about. This is specified using the ISO 8601 format. For example, 2020-06-01T13:15:02.001Z represents 1 millisecond past June 1, 2020 1:15:02 PM UTC.
    /// </summary>
    [JsonPropertyName("profileEndTime")]
    public required DateTimeOffset ProfileEndTime { get; init; }

    /// <summary>
    /// The list of recommendations that the analysis found for this profile.
    /// </summary>
    [JsonPropertyName("recommendations")]
    public required IReadOnlyList<Recommendation> Recommendations
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of anomalies that the analysis has found for this profile.
    /// </summary>
    [JsonPropertyName("anomalies")]
    public required IReadOnlyList<Anomaly> Anomalies
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetRecommendationsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ProfilingGroupName.ValueEquals(other.ProfilingGroupName)
            && ProfileStartTime.ValueEquals(other.ProfileStartTime)
            && ProfileEndTime.ValueEquals(other.ProfileEndTime)
            && Recommendations.ValueEquals(other.Recommendations)
            && Anomalies.ValueEquals(other.Anomalies)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ProfilingGroupName);
        hash.AddValue(ProfileStartTime);
        hash.AddValue(ProfileEndTime);
        hash.AddValue(Recommendations);
        hash.AddValue(Anomalies);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

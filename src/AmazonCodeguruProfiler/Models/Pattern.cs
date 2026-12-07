using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodeguruProfiler.Core.Extensions;
using AmazonCodeguruProfiler.Core.Models;

namespace AmazonCodeguruProfiler.Models;

public record Pattern
{
    /// <summary>
    /// The universally unique identifier (UUID) of this pattern.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// The name for this pattern.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The description of the recommendation. This explains a potential inefficiency in a profiled application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// A string that contains the steps recommended to address the potential inefficiency.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resolutionSteps")]
    public string? ResolutionSteps { get; init; }

    /// <summary>
    /// A list of frame names that were searched during the analysis that generated a recommendation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetFrames")]
    public IReadOnlyList<IReadOnlyList<string>>? TargetFrames { get; init; }

    /// <summary>
    /// The percentage of time an application spends in one method that triggers a recommendation. The percentage of time is the same as the percentage of the total gathered sample counts during analysis.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thresholdPercent")]
    public double? ThresholdPercent { get; init; }

    /// <summary>
    /// A list of the different counters used to determine if there is a match.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("countersToAggregate")]
    public IReadOnlyList<string>? CountersToAggregate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Pattern? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && ResolutionSteps.ValueEquals(other.ResolutionSteps)
            && TargetFrames.ValueEquals(other.TargetFrames)
            && ThresholdPercent.ValueEquals(other.ThresholdPercent)
            && CountersToAggregate.ValueEquals(other.CountersToAggregate)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(ResolutionSteps);
        hash.AddValue(TargetFrames);
        hash.AddValue(ThresholdPercent);
        hash.AddValue(CountersToAggregate);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodeguruProfiler.Core.Extensions;
using AmazonCodeguruProfiler.Core.Models;

namespace AmazonCodeguruProfiler.Models;

public record Anomaly
{
    [JsonPropertyName("metric")]
    public required Metric Metric
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The reason for which metric was flagged as anomalous.
    /// </summary>
    [JsonPropertyName("reason")]
    public required string Reason
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of the instances of the detected anomalies during the requested period.
    /// </summary>
    [JsonPropertyName("instances")]
    public required IReadOnlyList<AnomalyInstance> Instances
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Anomaly? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Metric.ValueEquals(other.Metric)
            && Reason.ValueEquals(other.Reason)
            && Instances.ValueEquals(other.Instances)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Metric);
        hash.AddValue(Reason);
        hash.AddValue(Instances);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodeguruProfiler.Core.Extensions;
using AmazonCodeguruProfiler.Core.Models;

namespace AmazonCodeguruProfiler.Models;

public record AgentConfiguration
{
    /// <summary>
    /// A Boolean that specifies whether the profiling agent collects profiling data or not. Set to true to enable profiling.
    /// </summary>
    [JsonPropertyName("shouldProfile")]
    public required bool ShouldProfile { get; init; }

    /// <summary>
    /// How long a profiling agent should send profiling data using ConfigureAgent . For example, if this is set to 300, the profiling agent calls ConfigureAgent every 5 minutes to submit the profiled data collected during that period.
    /// </summary>
    [JsonPropertyName("periodInSeconds")]
    public required int PeriodInSeconds { get; init; }

    /// <summary>
    /// Parameters used by the profiler. The valid parameters are: MaxStackDepth - The maximum depth of the stacks in the code that is represented in the profile. For example, if CodeGuru Profiler finds a method A, which calls method B, which calls method C, which calls method D, then the depth is 4. If the maxDepth is set to 2, then the profiler evaluates A and B. MemoryUsageLimitPercent - The percentage of memory that is used by the profiler. MinimumTimeForReportingInMilliseconds - The minimum time in milliseconds between sending reports. ReportingIntervalInMilliseconds - The reporting interval in m
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("agentParameters")]
    public IReadOnlyDictionary<string, string>? AgentParameters
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AgentConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ShouldProfile.ValueEquals(other.ShouldProfile)
            && PeriodInSeconds.ValueEquals(other.PeriodInSeconds)
            && AgentParameters.ValueEquals(other.AgentParameters)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ShouldProfile);
        hash.AddValue(PeriodInSeconds);
        hash.AddValue(AgentParameters);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

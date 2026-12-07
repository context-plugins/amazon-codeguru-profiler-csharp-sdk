using System.Text.Json.Serialization;
using AmazonCodeguruProfiler.Core.Models;

namespace AmazonCodeguruProfiler.Models;

public record AgentOrchestrationConfig
{
    /// <summary>
    /// A Boolean that specifies whether the profiling agent collects profiling data or not. Set to true to enable profiling.
    /// </summary>
    [JsonPropertyName("profilingEnabled")]
    public required bool ProfilingEnabled { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

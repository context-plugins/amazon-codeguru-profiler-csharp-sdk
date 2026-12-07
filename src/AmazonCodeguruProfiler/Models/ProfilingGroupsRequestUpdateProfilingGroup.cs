using System;
using System.Text.Json.Serialization;
using AmazonCodeguruProfiler.Core.Models;

namespace AmazonCodeguruProfiler.Models;

public record ProfilingGroupsRequestUpdateProfilingGroup
{
    [JsonPropertyName("agentOrchestrationConfig")]
    public required AgentOrchestrationConfig AgentOrchestrationConfig
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

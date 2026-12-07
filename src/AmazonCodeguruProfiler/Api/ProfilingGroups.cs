using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using AmazonCodeguruProfiler.Core;
using AmazonCodeguruProfiler.Core.Exceptions;
using AmazonCodeguruProfiler.Core.Extensions;
using AmazonCodeguruProfiler.Core.Models;
using AmazonCodeguruProfiler.Core.Request;
using AmazonCodeguruProfiler.Core.Response;
using AmazonCodeguruProfiler.Errors;
using AmazonCodeguruProfiler.Models;
using AmazonCodeguruProfiler.Requests.ProfilingGroups;

namespace AmazonCodeguruProfiler.Api;

public sealed class ProfilingGroups
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ProfilingGroups(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Add Notification Channels
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AddNotificationChannelsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AddNotificationChannelsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Add up to 2 anomaly notifications channels for a profiling group.
    /// </remarks>
    public Task<AddNotificationChannelsResponse> AddNotificationChannels(AddNotificationChannelsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/profilingGroups/{profilingGroupName}/notificationConfiguration"),
            [new TemplateParam("profilingGroupName", request.ProfilingGroupName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AddNotificationChannelsResponse>(),
            AddNotificationChannelsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Get Frame Metric Data
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchGetFrameMetricDataResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchGetFrameMetricDataError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the time series of values for a requested list of frame metrics from a time period.
    /// </remarks>
    public Task<BatchGetFrameMetricDataResponse> BatchGetFrameMetricData(BatchGetFrameMetricDataRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/profilingGroups/{profilingGroupName}/frames/-/metrics"),
            [new TemplateParam("profilingGroupName", request.ProfilingGroupName)],
            [
                new Param("startTime", request.StartTime?.ToIso8601()),
                new Param("endTime", request.EndTime?.ToIso8601()),
                new Param("period", request.Period),
                new Param("targetResolution", request.TargetResolution),
            ],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchGetFrameMetricDataResponse>(),
            BatchGetFrameMetricDataError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Configure Agent
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ConfigureAgentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ConfigureAgentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Used by profiler agents to report their current state and to receive remote configuration updates. For example, ConfigureAgent can be used to tell an agent whether to profile or not and for how long to return profiling data.
    /// </remarks>
    public Task<ConfigureAgentResponse> ConfigureAgent(ConfigureAgentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/profilingGroups/{profilingGroupName}/configureAgent"),
            [new TemplateParam("profilingGroupName", request.ProfilingGroupName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ConfigureAgentResponse>(),
            ConfigureAgentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Profiling Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateProfilingGroupResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateProfilingGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a profiling group.
    /// </remarks>
    public Task<CreateProfilingGroupResponse> CreateProfilingGroup(CreateProfilingGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/profilingGroups"),
            [],
            [new Param("clientToken", request.ClientToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateProfilingGroupResponse>(),
            CreateProfilingGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Profiling Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteProfilingGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a profiling group.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteProfilingGroup(DeleteProfilingGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/profilingGroups/{profilingGroupName}"),
            [new TemplateParam("profilingGroupName", request.ProfilingGroupName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteProfilingGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Profiling Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeProfilingGroupResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeProfilingGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a ProfilingGroupDescription object that contains information about the requested profiling group.
    /// </remarks>
    public Task<DescribeProfilingGroupResponse> DescribeProfilingGroup(DescribeProfilingGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/profilingGroups/{profilingGroupName}"),
            [new TemplateParam("profilingGroupName", request.ProfilingGroupName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeProfilingGroupResponse>(),
            DescribeProfilingGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Notification Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetNotificationConfigurationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetNotificationConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get the current configuration for anomaly notifications for a profiling group.
    /// </remarks>
    public Task<GetNotificationConfigurationResponse> GetNotificationConfiguration(GetNotificationConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/profilingGroups/{profilingGroupName}/notificationConfiguration"),
            [new TemplateParam("profilingGroupName", request.ProfilingGroupName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetNotificationConfigurationResponse>(),
            GetNotificationConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetPolicyResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetPolicyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the JSON-formatted resource-based policy on a profiling group.
    /// </remarks>
    public Task<GetPolicyResponse> GetPolicy(GetPolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/profilingGroups/{profilingGroupName}/policy"),
            [new TemplateParam("profilingGroupName", request.ProfilingGroupName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetPolicyResponse>(),
            GetPolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetProfileResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetProfileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets the aggregated profile of a profiling group for a specified time range. Amazon CodeGuru Profiler collects posted agent profiles for a profiling group into aggregated profiles. Because aggregated profiles expire over time GetProfile is not idempotent. Specify the time range for the requested aggregated profile using 1 or 2 of the following parameters: startTime, endTime, period. The maximum time range allowed is 7 days. If you specify all 3 parameters, an exception is thrown. If you specify only period, the latest aggregated profile is returned. Aggregated profiles are available with aggregation periods of 5 minutes, 1 hour, and 1 day, aligned to UTC. The aggregation period of an aggregated profile determines how long it is retained. For more information, see AggregatedProfileTime . The aggregated profile's aggregation period determines how long it is retained by CodeGuru Profiler. If the aggregation period is 5 minutes, the aggregated profile is retained for 15 days. If the aggregation period is 1 hour, the aggregated profile is retained for 60 days. If the aggregation period is 1 day, the aggregated profile is retained for 3 years. There are two use cases for calling GetProfi
    /// </remarks>
    public Task<GetProfileResponse> GetProfile(GetProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/profilingGroups/{profilingGroupName}/profile"),
            [new TemplateParam("profilingGroupName", request.ProfilingGroupName)],
            [
                new Param("startTime", request.StartTime?.ToIso8601()),
                new Param("period", request.Period),
                new Param("endTime", request.EndTime?.ToIso8601()),
                new Param("maxDepth", request.MaxDepth),
            ],
            [new HeaderParam("Accept", request.Accept)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetProfileResponse>(),
            GetProfileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Profile Times
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListProfileTimesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListProfileTimesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the start times of the available aggregated profiles of a profiling group for an aggregation period within the specified time range.
    /// </remarks>
    public Task<ListProfileTimesResponse> ListProfileTimes(ListProfileTimesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/profilingGroups/{profilingGroupName}/profileTimes"),
            [new TemplateParam("profilingGroupName", request.ProfilingGroupName)],
            [
                new Param("startTime", request.StartTime.ToIso8601()),
                new Param("endTime", request.EndTime.ToIso8601()),
                new Param("period", request.Period),
                new Param("orderBy", request.OrderBy),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListProfileTimesResponse>(),
            ListProfileTimesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Profiling Groups
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListProfilingGroupsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListProfilingGroupsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of profiling groups. The profiling groups are returned as ProfilingGroupDescription objects.
    /// </remarks>
    public Task<ListProfilingGroupsResponse> ListProfilingGroups(ListProfilingGroupsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/profilingGroups"),
            [],
            [
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("includeDescription", request.IncludeDescription),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListProfilingGroupsResponse>(),
            ListProfilingGroupsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Post Agent Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostAgentProfileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Submits profiling data to an aggregated profile of a profiling group. To get an aggregated profile that is created with this profiling data, use GetProfile .
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> PostAgentProfile(PostAgentProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/profilingGroups/{profilingGroupName}/agentProfile"),
            [new TemplateParam("profilingGroupName", request.ProfilingGroupName)],
            [new Param("profileToken", request.ProfileToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            PostAgentProfileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Put Permission
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PutPermissionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PutPermissionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Adds permissions to a profiling group's resource-based policy that are provided using an action group. If a profiling group doesn't have a resource-based policy, one is created for it using the permissions in the action group and the roles and users in the principals parameter. The one supported action group that can be added is agentPermission which grants ConfigureAgent and PostAgent permissions. For more information, see Resource-based policies in CodeGuru Profiler in the Amazon CodeGuru Profiler User Guide, ConfigureAgent , and PostAgentProfile . The first time you call PutPermission on a profiling group, do not specify a revisionId because it doesn't have a resource-based policy. Subsequent calls must provide a revisionId to specify which revision of the resource-based policy to add the permissions to. The response contains the profiling group's JSON-formatted resource policy.
    /// </remarks>
    public Task<PutPermissionResponse> PutPermission(PutPermissionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/profilingGroups/{profilingGroupName}/policy/{actionGroup}"),
            [
                new TemplateParam("profilingGroupName", request.ProfilingGroupName),
                new TemplateParam("actionGroup", request.ActionGroup),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PutPermissionResponse>(),
            PutPermissionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Remove Notification Channel
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RemoveNotificationChannelResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RemoveNotificationChannelError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Remove one anomaly notifications channel for a profiling group.
    /// </remarks>
    public Task<RemoveNotificationChannelResponse> RemoveNotificationChannel(RemoveNotificationChannelRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/profilingGroups/{profilingGroupName}/notificationConfiguration/{channelId}"),
            [
                new TemplateParam("profilingGroupName", request.ProfilingGroupName),
                new TemplateParam("channelId", request.ChannelId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<RemoveNotificationChannelResponse>(),
            RemoveNotificationChannelError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Remove Permission
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RemovePermissionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RemovePermissionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Removes permissions from a profiling group's resource-based policy that are provided using an action group. The one supported action group that can be removed is agentPermission which grants ConfigureAgent and PostAgent permissions. For more information, see Resource-based policies in CodeGuru Profiler in the Amazon CodeGuru Profiler User Guide, ConfigureAgent , and PostAgentProfile .
    /// </remarks>
    public Task<RemovePermissionResponse> RemovePermission(RemovePermissionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/profilingGroups/{profilingGroupName}/policy/{actionGroup}"),
            [
                new TemplateParam("profilingGroupName", request.ProfilingGroupName),
                new TemplateParam("actionGroup", request.ActionGroup),
            ],
            [new Param("revisionId", request.RevisionId)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<RemovePermissionResponse>(),
            RemovePermissionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Profiling Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateProfilingGroupResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateProfilingGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates a profiling group.
    /// </remarks>
    public Task<UpdateProfilingGroupResponse> UpdateProfilingGroup(UpdateProfilingGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/profilingGroups/{profilingGroupName}"),
            [new TemplateParam("profilingGroupName", request.ProfilingGroupName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateProfilingGroupResponse>(),
            UpdateProfilingGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}

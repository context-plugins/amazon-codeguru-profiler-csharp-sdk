# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and where an operation offers an `…AsResult` sibling, that sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonCodeguruProfilerClient](src/AmazonCodeguruProfiler/AmazonCodeguruProfilerClient.cs)

## InternalApi

> Source: [InternalApi](src/AmazonCodeguruProfiler/Api/InternalApi.cs)

<details>
<summary><code>Task&lt;GetFindingsReportAccountSummaryResponse&gt; GetFindingsReportAccountSummary(GetFindingsReportAccountSummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of FindingsReportSummary objects that contain analysis results for all profiling groups in your AWS account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.InternalApi.GetFindingsReportAccountSummary(
        new GetFindingsReportAccountSummaryRequest());
    // TODO: Handle 'response' of type GetFindingsReportAccountSummaryResponse
}
catch (ApiException<GetFindingsReportAccountSummaryError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetFindingsReportAccountSummaryRequest](src/AmazonCodeguruProfiler/Requests/InternalApi/GetFindingsReportAccountSummaryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetFindingsReportAccountSummaryResponse](src/AmazonCodeguruProfiler/Models/GetFindingsReportAccountSummaryResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCodeguruProfiler/Core/Exceptions/ApiException.cs)&lt;[GetFindingsReportAccountSummaryError](src/AmazonCodeguruProfiler/Errors/GetFindingsReportAccountSummaryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetRecommendationsResponse&gt; GetRecommendations(GetRecommendationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of Recommendation objects that contain recommendations for a profiling group for a given time period. A list of Anomaly objects that contains details about anomalies detected in the profiling group for the same time period is also returned.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.InternalApi.GetRecommendations(new GetRecommendationsRequest
    {
        ProfilingGroupName = "some example string",
        StartTime = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
        EndTime = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
    });
    // TODO: Handle 'response' of type GetRecommendationsResponse
}
catch (ApiException<GetRecommendationsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRecommendationsRequest](src/AmazonCodeguruProfiler/Requests/InternalApi/GetRecommendationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetRecommendationsResponse](src/AmazonCodeguruProfiler/Models/GetRecommendationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCodeguruProfiler/Core/Exceptions/ApiException.cs)&lt;[GetRecommendationsError](src/AmazonCodeguruProfiler/Errors/GetRecommendationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListFindingsReportsResponse&gt; ListFindingsReports(ListFindingsReportsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List the available reports for a given profiling group and time range.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.InternalApi.ListFindingsReports(new ListFindingsReportsRequest
    {
        ProfilingGroupName = "some example string",
        StartTime = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
        EndTime = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
    });
    // TODO: Handle 'response' of type ListFindingsReportsResponse
}
catch (ApiException<ListFindingsReportsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListFindingsReportsRequest](src/AmazonCodeguruProfiler/Requests/InternalApi/ListFindingsReportsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListFindingsReportsResponse](src/AmazonCodeguruProfiler/Models/ListFindingsReportsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCodeguruProfiler/Core/Exceptions/ApiException.cs)&lt;[ListFindingsReportsError](src/AmazonCodeguruProfiler/Errors/ListFindingsReportsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; SubmitFeedback(SubmitFeedbackRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sends feedback to CodeGuru Profiler about whether the anomaly detected by the analysis is useful or not.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.InternalApi.SubmitFeedback(new SubmitFeedbackRequest
    {
        ProfilingGroupName = "some example string",
        AnomalyInstanceId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<SubmitFeedbackError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SubmitFeedbackRequest](src/AmazonCodeguruProfiler/Requests/InternalApi/SubmitFeedbackRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonCodeguruProfiler/Core/Exceptions/ApiException.cs)&lt;[SubmitFeedbackError](src/AmazonCodeguruProfiler/Errors/SubmitFeedbackError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ProfilingGroups

> Source: [ProfilingGroups](src/AmazonCodeguruProfiler/Api/ProfilingGroups.cs)

<details>
<summary><code>Task&lt;AddNotificationChannelsResponse&gt; AddNotificationChannels(AddNotificationChannelsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Add up to 2 anomaly notifications channels for a profiling group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ProfilingGroups.AddNotificationChannels(new AddNotificationChannelsRequest
    {
        ProfilingGroupName = "some example string",
    });
    // TODO: Handle 'response' of type AddNotificationChannelsResponse
}
catch (ApiException<AddNotificationChannelsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddNotificationChannelsRequest](src/AmazonCodeguruProfiler/Requests/ProfilingGroups/AddNotificationChannelsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AddNotificationChannelsResponse](src/AmazonCodeguruProfiler/Models/AddNotificationChannelsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCodeguruProfiler/Core/Exceptions/ApiException.cs)&lt;[AddNotificationChannelsError](src/AmazonCodeguruProfiler/Errors/AddNotificationChannelsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BatchGetFrameMetricDataResponse&gt; BatchGetFrameMetricData(BatchGetFrameMetricDataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the time series of values for a requested list of frame metrics from a time period.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ProfilingGroups.BatchGetFrameMetricData(new BatchGetFrameMetricDataRequest
    {
        ProfilingGroupName = "some example string",
    });
    // TODO: Handle 'response' of type BatchGetFrameMetricDataResponse
}
catch (ApiException<BatchGetFrameMetricDataError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchGetFrameMetricDataRequest](src/AmazonCodeguruProfiler/Requests/ProfilingGroups/BatchGetFrameMetricDataRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchGetFrameMetricDataResponse](src/AmazonCodeguruProfiler/Models/BatchGetFrameMetricDataResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCodeguruProfiler/Core/Exceptions/ApiException.cs)&lt;[BatchGetFrameMetricDataError](src/AmazonCodeguruProfiler/Errors/BatchGetFrameMetricDataError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ConfigureAgentResponse&gt; ConfigureAgent(ConfigureAgentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Used by profiler agents to report their current state and to receive remote configuration updates. For example, ConfigureAgent can be used to tell an agent whether to profile or not and for how long to return profiling data.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ProfilingGroups.ConfigureAgent(new ConfigureAgentRequest
    {
        ProfilingGroupName = "some example string",
    });
    // TODO: Handle 'response' of type ConfigureAgentResponse
}
catch (ApiException<ConfigureAgentError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ConfigureAgentRequest](src/AmazonCodeguruProfiler/Requests/ProfilingGroups/ConfigureAgentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ConfigureAgentResponse](src/AmazonCodeguruProfiler/Models/ConfigureAgentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCodeguruProfiler/Core/Exceptions/ApiException.cs)&lt;[ConfigureAgentError](src/AmazonCodeguruProfiler/Errors/ConfigureAgentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateProfilingGroupResponse&gt; CreateProfilingGroup(CreateProfilingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a profiling group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ProfilingGroups.CreateProfilingGroup(new CreateProfilingGroupRequest
    {
        ClientToken = "some example string",
    });
    // TODO: Handle 'response' of type CreateProfilingGroupResponse
}
catch (ApiException<CreateProfilingGroupError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateProfilingGroupRequest](src/AmazonCodeguruProfiler/Requests/ProfilingGroups/CreateProfilingGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateProfilingGroupResponse](src/AmazonCodeguruProfiler/Models/CreateProfilingGroupResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCodeguruProfiler/Core/Exceptions/ApiException.cs)&lt;[CreateProfilingGroupError](src/AmazonCodeguruProfiler/Errors/CreateProfilingGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteProfilingGroup(DeleteProfilingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a profiling group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ProfilingGroups.DeleteProfilingGroup(new DeleteProfilingGroupRequest
    {
        ProfilingGroupName = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteProfilingGroupError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteProfilingGroupRequest](src/AmazonCodeguruProfiler/Requests/ProfilingGroups/DeleteProfilingGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonCodeguruProfiler/Core/Exceptions/ApiException.cs)&lt;[DeleteProfilingGroupError](src/AmazonCodeguruProfiler/Errors/DeleteProfilingGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeProfilingGroupResponse&gt; DescribeProfilingGroup(DescribeProfilingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a ProfilingGroupDescription object that contains information about the requested profiling group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ProfilingGroups.DescribeProfilingGroup(new DescribeProfilingGroupRequest
    {
        ProfilingGroupName = "some example string",
    });
    // TODO: Handle 'response' of type DescribeProfilingGroupResponse
}
catch (ApiException<DescribeProfilingGroupError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeProfilingGroupRequest](src/AmazonCodeguruProfiler/Requests/ProfilingGroups/DescribeProfilingGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeProfilingGroupResponse](src/AmazonCodeguruProfiler/Models/DescribeProfilingGroupResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCodeguruProfiler/Core/Exceptions/ApiException.cs)&lt;[DescribeProfilingGroupError](src/AmazonCodeguruProfiler/Errors/DescribeProfilingGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetNotificationConfigurationResponse&gt; GetNotificationConfiguration(GetNotificationConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the current configuration for anomaly notifications for a profiling group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ProfilingGroups.GetNotificationConfiguration(new GetNotificationConfigurationRequest
    {
        ProfilingGroupName = "some example string",
    });
    // TODO: Handle 'response' of type GetNotificationConfigurationResponse
}
catch (ApiException<GetNotificationConfigurationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetNotificationConfigurationRequest](src/AmazonCodeguruProfiler/Requests/ProfilingGroups/GetNotificationConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetNotificationConfigurationResponse](src/AmazonCodeguruProfiler/Models/GetNotificationConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCodeguruProfiler/Core/Exceptions/ApiException.cs)&lt;[GetNotificationConfigurationError](src/AmazonCodeguruProfiler/Errors/GetNotificationConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetPolicyResponse&gt; GetPolicy(GetPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the JSON-formatted resource-based policy on a profiling group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ProfilingGroups.GetPolicy(new GetPolicyRequest
    {
        ProfilingGroupName = "some example string",
    });
    // TODO: Handle 'response' of type GetPolicyResponse
}
catch (ApiException<GetPolicyError> ex)
{
    if (ex.Error.TryGetResourceNotFoundException(out var error))
    {
        // TODO: Handle 'error' of type ResourceNotFoundException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPolicyRequest](src/AmazonCodeguruProfiler/Requests/ProfilingGroups/GetPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetPolicyResponse](src/AmazonCodeguruProfiler/Models/GetPolicyResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCodeguruProfiler/Core/Exceptions/ApiException.cs)&lt;[GetPolicyError](src/AmazonCodeguruProfiler/Errors/GetPolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetProfileResponse&gt; GetProfile(GetProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the aggregated profile of a profiling group for a specified time range. Amazon CodeGuru Profiler collects posted agent profiles for a profiling group into aggregated profiles. Because aggregated profiles expire over time GetProfile is not idempotent. Specify the time range for the requested aggregated profile using 1 or 2 of the following parameters: startTime, endTime, period. The maximum time range allowed is 7 days. If you specify all 3 parameters, an exception is thrown. If you specify only period, the latest aggregated profile is returned. Aggregated profiles are available with aggregation periods of 5 minutes, 1 hour, and 1 day, aligned to UTC. The aggregation period of an aggregated profile determines how long it is retained. For more information, see AggregatedProfileTime . The aggregated profile's aggregation period determines how long it is retained by CodeGuru Profiler. If the aggregation period is 5 minutes, the aggregated profile is retained for 15 days. If the aggregation period is 1 hour, the aggregated profile is retained for 60 days. If the aggregation period is 1 day, the aggregated profile is retained for 3 years. There are two use cases for calling GetProfi

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ProfilingGroups.GetProfile(new GetProfileRequest
    {
        ProfilingGroupName = "some example string",
    });
    // TODO: Handle 'response' of type GetProfileResponse
}
catch (ApiException<GetProfileError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetProfileRequest](src/AmazonCodeguruProfiler/Requests/ProfilingGroups/GetProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetProfileResponse](src/AmazonCodeguruProfiler/Models/GetProfileResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCodeguruProfiler/Core/Exceptions/ApiException.cs)&lt;[GetProfileError](src/AmazonCodeguruProfiler/Errors/GetProfileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListProfileTimesResponse&gt; ListProfileTimes(ListProfileTimesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the start times of the available aggregated profiles of a profiling group for an aggregation period within the specified time range.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ProfilingGroups.ListProfileTimes(new ListProfileTimesRequest
    {
        ProfilingGroupName = "some example string",
        StartTime = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
        EndTime = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
        Period = "some example string",
    });
    // TODO: Handle 'response' of type ListProfileTimesResponse
}
catch (ApiException<ListProfileTimesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListProfileTimesRequest](src/AmazonCodeguruProfiler/Requests/ProfilingGroups/ListProfileTimesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListProfileTimesResponse](src/AmazonCodeguruProfiler/Models/ListProfileTimesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCodeguruProfiler/Core/Exceptions/ApiException.cs)&lt;[ListProfileTimesError](src/AmazonCodeguruProfiler/Errors/ListProfileTimesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListProfilingGroupsResponse&gt; ListProfilingGroups(ListProfilingGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of profiling groups. The profiling groups are returned as ProfilingGroupDescription objects.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ProfilingGroups.ListProfilingGroups(new ListProfilingGroupsRequest());
    // TODO: Handle 'response' of type ListProfilingGroupsResponse
}
catch (ApiException<ListProfilingGroupsError> ex)
{
    if (ex.Error.TryGetThrottlingException(out var error))
    {
        // TODO: Handle 'error' of type ThrottlingException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListProfilingGroupsRequest](src/AmazonCodeguruProfiler/Requests/ProfilingGroups/ListProfilingGroupsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListProfilingGroupsResponse](src/AmazonCodeguruProfiler/Models/ListProfilingGroupsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCodeguruProfiler/Core/Exceptions/ApiException.cs)&lt;[ListProfilingGroupsError](src/AmazonCodeguruProfiler/Errors/ListProfilingGroupsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; PostAgentProfile(PostAgentProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Submits profiling data to an aggregated profile of a profiling group. To get an aggregated profile that is created with this profiling data, use GetProfile .

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ProfilingGroups.PostAgentProfile(new PostAgentProfileRequest
    {
        ProfilingGroupName = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<PostAgentProfileError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostAgentProfileRequest](src/AmazonCodeguruProfiler/Requests/ProfilingGroups/PostAgentProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonCodeguruProfiler/Core/Exceptions/ApiException.cs)&lt;[PostAgentProfileError](src/AmazonCodeguruProfiler/Errors/PostAgentProfileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PutPermissionResponse&gt; PutPermission(PutPermissionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds permissions to a profiling group's resource-based policy that are provided using an action group. If a profiling group doesn't have a resource-based policy, one is created for it using the permissions in the action group and the roles and users in the principals parameter. The one supported action group that can be added is agentPermission which grants ConfigureAgent and PostAgent permissions. For more information, see Resource-based policies in CodeGuru Profiler in the Amazon CodeGuru Profiler User Guide, ConfigureAgent , and PostAgentProfile . The first time you call PutPermission on a profiling group, do not specify a revisionId because it doesn't have a resource-based policy. Subsequent calls must provide a revisionId to specify which revision of the resource-based policy to add the permissions to. The response contains the profiling group's JSON-formatted resource policy.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ProfilingGroups.PutPermission(new PutPermissionRequest
    {
        ProfilingGroupName = "some example string",
        ActionGroup = "some example string",
    });
    // TODO: Handle 'response' of type PutPermissionResponse
}
catch (ApiException<PutPermissionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutPermissionRequest](src/AmazonCodeguruProfiler/Requests/ProfilingGroups/PutPermissionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PutPermissionResponse](src/AmazonCodeguruProfiler/Models/PutPermissionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCodeguruProfiler/Core/Exceptions/ApiException.cs)&lt;[PutPermissionError](src/AmazonCodeguruProfiler/Errors/PutPermissionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RemoveNotificationChannelResponse&gt; RemoveNotificationChannel(RemoveNotificationChannelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Remove one anomaly notifications channel for a profiling group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ProfilingGroups.RemoveNotificationChannel(new RemoveNotificationChannelRequest
    {
        ProfilingGroupName = "some example string",
        ChannelId = "some example string",
    });
    // TODO: Handle 'response' of type RemoveNotificationChannelResponse
}
catch (ApiException<RemoveNotificationChannelError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RemoveNotificationChannelRequest](src/AmazonCodeguruProfiler/Requests/ProfilingGroups/RemoveNotificationChannelRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RemoveNotificationChannelResponse](src/AmazonCodeguruProfiler/Models/RemoveNotificationChannelResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCodeguruProfiler/Core/Exceptions/ApiException.cs)&lt;[RemoveNotificationChannelError](src/AmazonCodeguruProfiler/Errors/RemoveNotificationChannelError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RemovePermissionResponse&gt; RemovePermission(RemovePermissionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes permissions from a profiling group's resource-based policy that are provided using an action group. The one supported action group that can be removed is agentPermission which grants ConfigureAgent and PostAgent permissions. For more information, see Resource-based policies in CodeGuru Profiler in the Amazon CodeGuru Profiler User Guide, ConfigureAgent , and PostAgentProfile .

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ProfilingGroups.RemovePermission(new RemovePermissionRequest
    {
        ProfilingGroupName = "some example string",
        ActionGroup = "some example string",
        RevisionId = "some example string",
    });
    // TODO: Handle 'response' of type RemovePermissionResponse
}
catch (ApiException<RemovePermissionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RemovePermissionRequest](src/AmazonCodeguruProfiler/Requests/ProfilingGroups/RemovePermissionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RemovePermissionResponse](src/AmazonCodeguruProfiler/Models/RemovePermissionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCodeguruProfiler/Core/Exceptions/ApiException.cs)&lt;[RemovePermissionError](src/AmazonCodeguruProfiler/Errors/RemovePermissionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateProfilingGroupResponse&gt; UpdateProfilingGroup(UpdateProfilingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a profiling group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ProfilingGroups.UpdateProfilingGroup(new UpdateProfilingGroupRequest
    {
        ProfilingGroupName = "some example string",
    });
    // TODO: Handle 'response' of type UpdateProfilingGroupResponse
}
catch (ApiException<UpdateProfilingGroupError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateProfilingGroupRequest](src/AmazonCodeguruProfiler/Requests/ProfilingGroups/UpdateProfilingGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateProfilingGroupResponse](src/AmazonCodeguruProfiler/Models/UpdateProfilingGroupResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCodeguruProfiler/Core/Exceptions/ApiException.cs)&lt;[UpdateProfilingGroupError](src/AmazonCodeguruProfiler/Errors/UpdateProfilingGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Tags

> Source: [Tags](src/AmazonCodeguruProfiler/Api/Tags.cs)

<details>
<summary><code>Task&lt;ListTagsForResourceResponse&gt; ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of the tags that are assigned to a specified resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.ListTagsForResource(new ListTagsForResourceRequest
    {
        ResourceArn = "some example string",
    });
    // TODO: Handle 'response' of type ListTagsForResourceResponse
}
catch (ApiException<ListTagsForResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceRequest](src/AmazonCodeguruProfiler/Requests/Tags/ListTagsForResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTagsForResourceResponse](src/AmazonCodeguruProfiler/Models/ListTagsForResourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCodeguruProfiler/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonCodeguruProfiler/Errors/ListTagsForResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Use to assign one or more tags to a resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.TagResource(new TagResourceRequest { ResourceArn = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<TagResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceRequest](src/AmazonCodeguruProfiler/Requests/Tags/TagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonCodeguruProfiler/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonCodeguruProfiler/Errors/TagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Use to remove one or more tags from a resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.UntagResource(new UntagResourceRequest
    {
        ResourceArn = "some example string",
        TagKeys = ["some example string"],
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UntagResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceRequest](src/AmazonCodeguruProfiler/Requests/Tags/UntagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonCodeguruProfiler/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonCodeguruProfiler/Errors/UntagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>


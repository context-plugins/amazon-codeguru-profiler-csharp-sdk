<!-- Generated file — do not edit; regenerated with the SDK. -->

# ProfilingGroups — operations

Accessor: `client.ProfilingGroups` · Source: `src/AmazonCodeguruProfiler/Api/ProfilingGroups.cs` · 16 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddNotificationChannels

- **Auth**: `options.Sigv4`
- **Signature**: `AddNotificationChannels(AddNotificationChannelsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProfilingGroupName`
- **Returns**: `AddNotificationChannelsResponse`
- **Error**: `ApiException<AddNotificationChannelsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddNotificationChannelsRequest` | `src/AmazonCodeguruProfiler/Requests/ProfilingGroups/AddNotificationChannelsRequest.cs` |
| `ProfilingGroupsNotificationConfigurationRequest` | `src/AmazonCodeguruProfiler/Models/ProfilingGroupsNotificationConfigurationRequest.cs` |
| `AddNotificationChannelsResponse` | `src/AmazonCodeguruProfiler/Models/AddNotificationChannelsResponse.cs` |
| `AddNotificationChannelsError` | `src/AmazonCodeguruProfiler/Errors/AddNotificationChannelsError.cs` |
| `ValidationExceptionModel` | `src/AmazonCodeguruProfiler/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCodeguruProfiler/Models/ServiceQuotaExceededException.cs` |
| `ResourceNotFoundException` | `src/AmazonCodeguruProfiler/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCodeguruProfiler/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCodeguruProfiler/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCodeguruProfiler/Models/InternalServerException.cs` |

### BatchGetFrameMetricData

- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetFrameMetricData(BatchGetFrameMetricDataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProfilingGroupName`
- **Query params (wire ← C#)**: `startTime` ← `StartTime`, `endTime` ← `EndTime`, `period` ← `Period`, `targetResolution` ← `TargetResolution`
- **Returns**: `BatchGetFrameMetricDataResponse`
- **Error**: `ApiException<BatchGetFrameMetricDataError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetFrameMetricDataRequest` | `src/AmazonCodeguruProfiler/Requests/ProfilingGroups/BatchGetFrameMetricDataRequest.cs` |
| `ProfilingGroupsFramesMetricsRequest` | `src/AmazonCodeguruProfiler/Models/ProfilingGroupsFramesMetricsRequest.cs` |
| `BatchGetFrameMetricDataResponse` | `src/AmazonCodeguruProfiler/Models/BatchGetFrameMetricDataResponse.cs` |
| `BatchGetFrameMetricDataError` | `src/AmazonCodeguruProfiler/Errors/BatchGetFrameMetricDataError.cs` |
| `ValidationExceptionModel` | `src/AmazonCodeguruProfiler/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonCodeguruProfiler/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCodeguruProfiler/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCodeguruProfiler/Models/InternalServerException.cs` |

### ConfigureAgent

- **Auth**: `options.Sigv4`
- **Signature**: `ConfigureAgent(ConfigureAgentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProfilingGroupName`
- **Returns**: `ConfigureAgentResponse`
- **Error**: `ApiException<ConfigureAgentError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ConfigureAgentRequest` | `src/AmazonCodeguruProfiler/Requests/ProfilingGroups/ConfigureAgentRequest.cs` |
| `ProfilingGroupsConfigureAgentRequest` | `src/AmazonCodeguruProfiler/Models/ProfilingGroupsConfigureAgentRequest.cs` |
| `ConfigureAgentResponse` | `src/AmazonCodeguruProfiler/Models/ConfigureAgentResponse.cs` |
| `ConfigureAgentError` | `src/AmazonCodeguruProfiler/Errors/ConfigureAgentError.cs` |
| `ValidationExceptionModel` | `src/AmazonCodeguruProfiler/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonCodeguruProfiler/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCodeguruProfiler/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCodeguruProfiler/Models/InternalServerException.cs` |

### CreateProfilingGroup

- **Auth**: `options.Sigv4`
- **Signature**: `CreateProfilingGroup(CreateProfilingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClientToken`
- **Query params (wire ← C#)**: `clientToken` ← `ClientToken`
- **Returns**: `CreateProfilingGroupResponse`
- **Error**: `ApiException<CreateProfilingGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateProfilingGroupRequest` | `src/AmazonCodeguruProfiler/Requests/ProfilingGroups/CreateProfilingGroupRequest.cs` |
| `ProfilingGroupsRequest` | `src/AmazonCodeguruProfiler/Models/ProfilingGroupsRequest.cs` |
| `CreateProfilingGroupResponse` | `src/AmazonCodeguruProfiler/Models/CreateProfilingGroupResponse.cs` |
| `CreateProfilingGroupError` | `src/AmazonCodeguruProfiler/Errors/CreateProfilingGroupError.cs` |
| `ValidationExceptionModel` | `src/AmazonCodeguruProfiler/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCodeguruProfiler/Models/ServiceQuotaExceededException.cs` |
| `ConflictException` | `src/AmazonCodeguruProfiler/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCodeguruProfiler/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCodeguruProfiler/Models/InternalServerException.cs` |

### DeleteProfilingGroup

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteProfilingGroup(DeleteProfilingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProfilingGroupName`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteProfilingGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteProfilingGroupRequest` | `src/AmazonCodeguruProfiler/Requests/ProfilingGroups/DeleteProfilingGroupRequest.cs` |
| `DeleteProfilingGroupError` | `src/AmazonCodeguruProfiler/Errors/DeleteProfilingGroupError.cs` |
| `ValidationExceptionModel` | `src/AmazonCodeguruProfiler/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonCodeguruProfiler/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCodeguruProfiler/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCodeguruProfiler/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCodeguruProfiler/Models/InternalServerException.cs` |

### DescribeProfilingGroup

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeProfilingGroup(DescribeProfilingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProfilingGroupName`
- **Returns**: `DescribeProfilingGroupResponse`
- **Error**: `ApiException<DescribeProfilingGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeProfilingGroupRequest` | `src/AmazonCodeguruProfiler/Requests/ProfilingGroups/DescribeProfilingGroupRequest.cs` |
| `DescribeProfilingGroupResponse` | `src/AmazonCodeguruProfiler/Models/DescribeProfilingGroupResponse.cs` |
| `DescribeProfilingGroupError` | `src/AmazonCodeguruProfiler/Errors/DescribeProfilingGroupError.cs` |
| `ValidationExceptionModel` | `src/AmazonCodeguruProfiler/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonCodeguruProfiler/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCodeguruProfiler/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCodeguruProfiler/Models/InternalServerException.cs` |

### GetNotificationConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `GetNotificationConfiguration(GetNotificationConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProfilingGroupName`
- **Returns**: `GetNotificationConfigurationResponse`
- **Error**: `ApiException<GetNotificationConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetNotificationConfigurationRequest` | `src/AmazonCodeguruProfiler/Requests/ProfilingGroups/GetNotificationConfigurationRequest.cs` |
| `GetNotificationConfigurationResponse` | `src/AmazonCodeguruProfiler/Models/GetNotificationConfigurationResponse.cs` |
| `GetNotificationConfigurationError` | `src/AmazonCodeguruProfiler/Errors/GetNotificationConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonCodeguruProfiler/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonCodeguruProfiler/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCodeguruProfiler/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCodeguruProfiler/Models/InternalServerException.cs` |

### GetPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `GetPolicy(GetPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProfilingGroupName`
- **Returns**: `GetPolicyResponse`
- **Error**: `ApiException<GetPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPolicyRequest` | `src/AmazonCodeguruProfiler/Requests/ProfilingGroups/GetPolicyRequest.cs` |
| `GetPolicyResponse` | `src/AmazonCodeguruProfiler/Models/GetPolicyResponse.cs` |
| `GetPolicyError` | `src/AmazonCodeguruProfiler/Errors/GetPolicyError.cs` |
| `ResourceNotFoundException` | `src/AmazonCodeguruProfiler/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCodeguruProfiler/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCodeguruProfiler/Models/InternalServerException.cs` |

### GetProfile

- **Auth**: `options.Sigv4`
- **Signature**: `GetProfile(GetProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProfilingGroupName`
- **Query params (wire ← C#)**: `startTime` ← `StartTime`, `period` ← `Period`, `endTime` ← `EndTime`, `maxDepth` ← `MaxDepth`
- **Returns**: `GetProfileResponse`
- **Error**: `ApiException<GetProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetProfileRequest` | `src/AmazonCodeguruProfiler/Requests/ProfilingGroups/GetProfileRequest.cs` |
| `GetProfileResponse` | `src/AmazonCodeguruProfiler/Models/GetProfileResponse.cs` |
| `GetProfileError` | `src/AmazonCodeguruProfiler/Errors/GetProfileError.cs` |
| `ValidationExceptionModel` | `src/AmazonCodeguruProfiler/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonCodeguruProfiler/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCodeguruProfiler/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCodeguruProfiler/Models/InternalServerException.cs` |

### ListProfileTimes

- **Auth**: `options.Sigv4`
- **Signature**: `ListProfileTimes(ListProfileTimesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProfilingGroupName`, `StartTime`, `EndTime`, `Period`
- **Query params (wire ← C#)**: `startTime` ← `StartTime`, `endTime` ← `EndTime`, `period` ← `Period`, `orderBy` ← `OrderBy`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListProfileTimesResponse`
- **Error**: `ApiException<ListProfileTimesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListProfileTimesRequest` | `src/AmazonCodeguruProfiler/Requests/ProfilingGroups/ListProfileTimesRequest.cs` |
| `ListProfileTimesResponse` | `src/AmazonCodeguruProfiler/Models/ListProfileTimesResponse.cs` |
| `ListProfileTimesError` | `src/AmazonCodeguruProfiler/Errors/ListProfileTimesError.cs` |
| `ValidationExceptionModel` | `src/AmazonCodeguruProfiler/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonCodeguruProfiler/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCodeguruProfiler/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCodeguruProfiler/Models/InternalServerException.cs` |

### ListProfilingGroups

- **Auth**: `options.Sigv4`
- **Signature**: `ListProfilingGroups(ListProfilingGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `includeDescription` ← `IncludeDescription`
- **Returns**: `ListProfilingGroupsResponse`
- **Error**: `ApiException<ListProfilingGroupsError>` — **Case A (typed)**
- **Error accessors**: `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListProfilingGroupsRequest` | `src/AmazonCodeguruProfiler/Requests/ProfilingGroups/ListProfilingGroupsRequest.cs` |
| `ListProfilingGroupsResponse` | `src/AmazonCodeguruProfiler/Models/ListProfilingGroupsResponse.cs` |
| `ListProfilingGroupsError` | `src/AmazonCodeguruProfiler/Errors/ListProfilingGroupsError.cs` |
| `ThrottlingException` | `src/AmazonCodeguruProfiler/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCodeguruProfiler/Models/InternalServerException.cs` |

### PostAgentProfile

- **Auth**: `options.Sigv4`
- **Signature**: `PostAgentProfile(PostAgentProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProfilingGroupName`
- **Query params (wire ← C#)**: `profileToken` ← `ProfileToken`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<PostAgentProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostAgentProfileRequest` | `src/AmazonCodeguruProfiler/Requests/ProfilingGroups/PostAgentProfileRequest.cs` |
| `PostAgentProfileError` | `src/AmazonCodeguruProfiler/Errors/PostAgentProfileError.cs` |
| `ValidationExceptionModel` | `src/AmazonCodeguruProfiler/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonCodeguruProfiler/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCodeguruProfiler/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCodeguruProfiler/Models/InternalServerException.cs` |

### PutPermission

- **Auth**: `options.Sigv4`
- **Signature**: `PutPermission(PutPermissionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProfilingGroupName`, `ActionGroup`
- **Returns**: `PutPermissionResponse`
- **Error**: `ApiException<PutPermissionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutPermissionRequest` | `src/AmazonCodeguruProfiler/Requests/ProfilingGroups/PutPermissionRequest.cs` |
| `ProfilingGroupsPolicyRequest` | `src/AmazonCodeguruProfiler/Models/ProfilingGroupsPolicyRequest.cs` |
| `PutPermissionResponse` | `src/AmazonCodeguruProfiler/Models/PutPermissionResponse.cs` |
| `PutPermissionError` | `src/AmazonCodeguruProfiler/Errors/PutPermissionError.cs` |
| `ValidationExceptionModel` | `src/AmazonCodeguruProfiler/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonCodeguruProfiler/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCodeguruProfiler/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCodeguruProfiler/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCodeguruProfiler/Models/InternalServerException.cs` |

### RemoveNotificationChannel

- **Auth**: `options.Sigv4`
- **Signature**: `RemoveNotificationChannel(RemoveNotificationChannelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProfilingGroupName`, `ChannelId`
- **Returns**: `RemoveNotificationChannelResponse`
- **Error**: `ApiException<RemoveNotificationChannelError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveNotificationChannelRequest` | `src/AmazonCodeguruProfiler/Requests/ProfilingGroups/RemoveNotificationChannelRequest.cs` |
| `RemoveNotificationChannelResponse` | `src/AmazonCodeguruProfiler/Models/RemoveNotificationChannelResponse.cs` |
| `RemoveNotificationChannelError` | `src/AmazonCodeguruProfiler/Errors/RemoveNotificationChannelError.cs` |
| `ValidationExceptionModel` | `src/AmazonCodeguruProfiler/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonCodeguruProfiler/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCodeguruProfiler/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCodeguruProfiler/Models/InternalServerException.cs` |

### RemovePermission

- **Auth**: `options.Sigv4`
- **Signature**: `RemovePermission(RemovePermissionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProfilingGroupName`, `ActionGroup`, `RevisionId`
- **Query params (wire ← C#)**: `revisionId` ← `RevisionId`
- **Returns**: `RemovePermissionResponse`
- **Error**: `ApiException<RemovePermissionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemovePermissionRequest` | `src/AmazonCodeguruProfiler/Requests/ProfilingGroups/RemovePermissionRequest.cs` |
| `RemovePermissionResponse` | `src/AmazonCodeguruProfiler/Models/RemovePermissionResponse.cs` |
| `RemovePermissionError` | `src/AmazonCodeguruProfiler/Errors/RemovePermissionError.cs` |
| `ValidationExceptionModel` | `src/AmazonCodeguruProfiler/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonCodeguruProfiler/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCodeguruProfiler/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCodeguruProfiler/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCodeguruProfiler/Models/InternalServerException.cs` |

### UpdateProfilingGroup

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateProfilingGroup(UpdateProfilingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProfilingGroupName`
- **Returns**: `UpdateProfilingGroupResponse`
- **Error**: `ApiException<UpdateProfilingGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateProfilingGroupRequest` | `src/AmazonCodeguruProfiler/Requests/ProfilingGroups/UpdateProfilingGroupRequest.cs` |
| `ProfilingGroupsRequestUpdateProfilingGroup` | `src/AmazonCodeguruProfiler/Models/ProfilingGroupsRequestUpdateProfilingGroup.cs` |
| `UpdateProfilingGroupResponse` | `src/AmazonCodeguruProfiler/Models/UpdateProfilingGroupResponse.cs` |
| `UpdateProfilingGroupError` | `src/AmazonCodeguruProfiler/Errors/UpdateProfilingGroupError.cs` |
| `ValidationExceptionModel` | `src/AmazonCodeguruProfiler/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonCodeguruProfiler/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCodeguruProfiler/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCodeguruProfiler/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCodeguruProfiler/Models/InternalServerException.cs` |


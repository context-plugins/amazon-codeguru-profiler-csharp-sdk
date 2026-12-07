<!-- Generated file — do not edit; regenerated with the SDK. -->

# InternalApi — operations

Accessor: `client.InternalApi` · Source: `src/AmazonCodeguruProfiler/Api/InternalApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetFindingsReportAccountSummary

- **Auth**: `options.Sigv4`
- **Signature**: `GetFindingsReportAccountSummary(GetFindingsReportAccountSummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `dailyReportsOnly` ← `DailyReportsOnly`
- **Returns**: `GetFindingsReportAccountSummaryResponse`
- **Error**: `ApiException<GetFindingsReportAccountSummaryError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetFindingsReportAccountSummaryRequest` | `src/AmazonCodeguruProfiler/Requests/InternalApi/GetFindingsReportAccountSummaryRequest.cs` |
| `GetFindingsReportAccountSummaryResponse` | `src/AmazonCodeguruProfiler/Models/GetFindingsReportAccountSummaryResponse.cs` |
| `GetFindingsReportAccountSummaryError` | `src/AmazonCodeguruProfiler/Errors/GetFindingsReportAccountSummaryError.cs` |
| `ValidationExceptionModel` | `src/AmazonCodeguruProfiler/Models/ValidationExceptionModel.cs` |
| `ThrottlingException` | `src/AmazonCodeguruProfiler/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCodeguruProfiler/Models/InternalServerException.cs` |

### GetRecommendations

- **Auth**: `options.Sigv4`
- **Signature**: `GetRecommendations(GetRecommendationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProfilingGroupName`, `StartTime`, `EndTime`
- **Query params (wire ← C#)**: `startTime` ← `StartTime`, `endTime` ← `EndTime`, `locale` ← `Locale`
- **Returns**: `GetRecommendationsResponse`
- **Error**: `ApiException<GetRecommendationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRecommendationsRequest` | `src/AmazonCodeguruProfiler/Requests/InternalApi/GetRecommendationsRequest.cs` |
| `GetRecommendationsResponse` | `src/AmazonCodeguruProfiler/Models/GetRecommendationsResponse.cs` |
| `GetRecommendationsError` | `src/AmazonCodeguruProfiler/Errors/GetRecommendationsError.cs` |
| `ValidationExceptionModel` | `src/AmazonCodeguruProfiler/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonCodeguruProfiler/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCodeguruProfiler/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCodeguruProfiler/Models/InternalServerException.cs` |

### ListFindingsReports

- **Auth**: `options.Sigv4`
- **Signature**: `ListFindingsReports(ListFindingsReportsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProfilingGroupName`, `StartTime`, `EndTime`
- **Query params (wire ← C#)**: `startTime` ← `StartTime`, `endTime` ← `EndTime`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `dailyReportsOnly` ← `DailyReportsOnly`
- **Returns**: `ListFindingsReportsResponse`
- **Error**: `ApiException<ListFindingsReportsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListFindingsReportsRequest` | `src/AmazonCodeguruProfiler/Requests/InternalApi/ListFindingsReportsRequest.cs` |
| `ListFindingsReportsResponse` | `src/AmazonCodeguruProfiler/Models/ListFindingsReportsResponse.cs` |
| `ListFindingsReportsError` | `src/AmazonCodeguruProfiler/Errors/ListFindingsReportsError.cs` |
| `ValidationExceptionModel` | `src/AmazonCodeguruProfiler/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonCodeguruProfiler/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCodeguruProfiler/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCodeguruProfiler/Models/InternalServerException.cs` |

### SubmitFeedback

- **Auth**: `options.Sigv4`
- **Signature**: `SubmitFeedback(SubmitFeedbackRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProfilingGroupName`, `AnomalyInstanceId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<SubmitFeedbackError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SubmitFeedbackRequest` | `src/AmazonCodeguruProfiler/Requests/InternalApi/SubmitFeedbackRequest.cs` |
| `InternalProfilingGroupsAnomaliesFeedbackRequest` | `src/AmazonCodeguruProfiler/Models/InternalProfilingGroupsAnomaliesFeedbackRequest.cs` |
| `SubmitFeedbackError` | `src/AmazonCodeguruProfiler/Errors/SubmitFeedbackError.cs` |
| `ValidationExceptionModel` | `src/AmazonCodeguruProfiler/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonCodeguruProfiler/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCodeguruProfiler/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCodeguruProfiler/Models/InternalServerException.cs` |


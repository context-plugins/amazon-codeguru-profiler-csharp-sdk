<!-- Generated file — do not edit; regenerated with the SDK. -->

# Tags — operations

Accessor: `client.Tags` · Source: `src/AmazonCodeguruProfiler/Api/Tags.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListTagsForResource

- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Returns**: `ListTagsForResourceResponse`
- **Error**: `ApiException<ListTagsForResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResourceRequest` | `src/AmazonCodeguruProfiler/Requests/Tags/ListTagsForResourceRequest.cs` |
| `ListTagsForResourceResponse` | `src/AmazonCodeguruProfiler/Models/ListTagsForResourceResponse.cs` |
| `ListTagsForResourceError` | `src/AmazonCodeguruProfiler/Errors/ListTagsForResourceError.cs` |
| `ValidationExceptionModel` | `src/AmazonCodeguruProfiler/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonCodeguruProfiler/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonCodeguruProfiler/Models/InternalServerException.cs` |

### TagResource

- **Auth**: `options.Sigv4`
- **Signature**: `TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<TagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResourceRequest` | `src/AmazonCodeguruProfiler/Requests/Tags/TagResourceRequest.cs` |
| `TagsRequest` | `src/AmazonCodeguruProfiler/Models/TagsRequest.cs` |
| `TagResourceError` | `src/AmazonCodeguruProfiler/Errors/TagResourceError.cs` |
| `ValidationExceptionModel` | `src/AmazonCodeguruProfiler/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonCodeguruProfiler/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonCodeguruProfiler/Models/InternalServerException.cs` |

### UntagResource

- **Auth**: `options.Sigv4`
- **Signature**: `UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`, `TagKeys`
- **Query params (wire ← C#)**: `tagKeys` ← `TagKeys`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<UntagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResourceRequest` | `src/AmazonCodeguruProfiler/Requests/Tags/UntagResourceRequest.cs` |
| `UntagResourceError` | `src/AmazonCodeguruProfiler/Errors/UntagResourceError.cs` |
| `ValidationExceptionModel` | `src/AmazonCodeguruProfiler/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonCodeguruProfiler/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonCodeguruProfiler/Models/InternalServerException.cs` |


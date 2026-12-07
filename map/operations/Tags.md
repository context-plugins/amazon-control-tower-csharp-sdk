<!-- Generated file — do not edit; regenerated with the SDK. -->

# Tags — operations

Accessor: `client.Tags` · Source: `src/AmazonControlTower/Api/Tags.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListTagsForResource

- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Returns**: `ListTagsForResourceOutput`
- **Error**: `ApiException<ListTagsForResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResourceRequest` | `src/AmazonControlTower/Requests/Tags/ListTagsForResourceRequest.cs` |
| `ListTagsForResourceOutput` | `src/AmazonControlTower/Models/ListTagsForResourceOutput.cs` |
| `ListTagsForResourceError` | `src/AmazonControlTower/Errors/ListTagsForResourceError.cs` |
| `ValidationExceptionModel` | `src/AmazonControlTower/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonControlTower/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonControlTower/Models/InternalServerException.cs` |

### TagResource

- **Auth**: `options.Sigv4`
- **Signature**: `TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<TagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResourceRequest` | `src/AmazonControlTower/Requests/Tags/TagResourceRequest.cs` |
| `TagsRequest` | `src/AmazonControlTower/Models/TagsRequest.cs` |
| `TagResourceError` | `src/AmazonControlTower/Errors/TagResourceError.cs` |
| `ValidationExceptionModel` | `src/AmazonControlTower/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonControlTower/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonControlTower/Models/InternalServerException.cs` |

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
| `UntagResourceRequest` | `src/AmazonControlTower/Requests/Tags/UntagResourceRequest.cs` |
| `UntagResourceError` | `src/AmazonControlTower/Errors/UntagResourceError.cs` |
| `ValidationExceptionModel` | `src/AmazonControlTower/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonControlTower/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonControlTower/Models/InternalServerException.cs` |


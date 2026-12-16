<!-- Generated file — do not edit; regenerated with the SDK. -->

# Baselines — operations

Accessor: `client.Baselines` · Source: `src/AmazonControlTower/Api/Baselines.cs` · 9 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DisableBaseline

- **Auth**: `options.Sigv4`
- **Signature**: `DisableBaseline(DisableBaselineOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DisableBaselineOutput`
- **Result**: `Task<ApiResult<DisableBaselineOutput, DisableBaselineError>> DisableBaselineAsResult(DisableBaselineOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisableBaselineError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisableBaselineOperationRequest` | `src/AmazonControlTower/Requests/Baselines/DisableBaselineOperationRequest.cs` |
| `DisableBaselineRequest` | `src/AmazonControlTower/Models/DisableBaselineRequest.cs` |
| `DisableBaselineOutput` | `src/AmazonControlTower/Models/DisableBaselineOutput.cs` |
| `DisableBaselineError` | `src/AmazonControlTower/Errors/DisableBaselineError.cs` |
| `ValidationExceptionModel` | `src/AmazonControlTower/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonControlTower/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonControlTower/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonControlTower/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonControlTower/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonControlTower/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonControlTower/Models/InternalServerException.cs` |

### EnableBaseline

- **Auth**: `options.Sigv4`
- **Signature**: `EnableBaseline(EnableBaselineOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `EnableBaselineOutput`
- **Result**: `Task<ApiResult<EnableBaselineOutput, EnableBaselineError>> EnableBaselineAsResult(EnableBaselineOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<EnableBaselineError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `EnableBaselineOperationRequest` | `src/AmazonControlTower/Requests/Baselines/EnableBaselineOperationRequest.cs` |
| `EnableBaselineRequest` | `src/AmazonControlTower/Models/EnableBaselineRequest.cs` |
| `EnableBaselineOutput` | `src/AmazonControlTower/Models/EnableBaselineOutput.cs` |
| `EnableBaselineError` | `src/AmazonControlTower/Errors/EnableBaselineError.cs` |
| `ValidationExceptionModel` | `src/AmazonControlTower/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonControlTower/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonControlTower/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonControlTower/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonControlTower/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonControlTower/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonControlTower/Models/InternalServerException.cs` |

### GetBaseline

- **Auth**: `options.Sigv4`
- **Signature**: `GetBaseline(GetBaselineRequest1 request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetBaselineOutput`
- **Result**: `Task<ApiResult<GetBaselineOutput, GetBaselineError>> GetBaselineAsResult(GetBaselineRequest1 request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetBaselineError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetBaselineRequest1` | `src/AmazonControlTower/Requests/Baselines/GetBaselineRequest1.cs` |
| `GetBaselineRequest` | `src/AmazonControlTower/Models/GetBaselineRequest.cs` |
| `GetBaselineOutput` | `src/AmazonControlTower/Models/GetBaselineOutput.cs` |
| `GetBaselineError` | `src/AmazonControlTower/Errors/GetBaselineError.cs` |
| `ValidationExceptionModel` | `src/AmazonControlTower/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonControlTower/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonControlTower/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonControlTower/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonControlTower/Models/InternalServerException.cs` |

### GetBaselineOperation

- **Auth**: `options.Sigv4`
- **Signature**: `GetBaselineOperation(GetBaselineOperationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetBaselineOperationOutput`
- **Result**: `Task<ApiResult<GetBaselineOperationOutput, GetBaselineOperationError>> GetBaselineOperationAsResult(GetBaselineOperationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetBaselineOperationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetBaselineOperationOperationRequest` | `src/AmazonControlTower/Requests/Baselines/GetBaselineOperationOperationRequest.cs` |
| `GetBaselineOperationRequest` | `src/AmazonControlTower/Models/GetBaselineOperationRequest.cs` |
| `GetBaselineOperationOutput` | `src/AmazonControlTower/Models/GetBaselineOperationOutput.cs` |
| `GetBaselineOperationError` | `src/AmazonControlTower/Errors/GetBaselineOperationError.cs` |
| `ValidationExceptionModel` | `src/AmazonControlTower/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonControlTower/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonControlTower/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonControlTower/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonControlTower/Models/InternalServerException.cs` |

### GetEnabledBaseline

- **Auth**: `options.Sigv4`
- **Signature**: `GetEnabledBaseline(GetEnabledBaselineOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetEnabledBaselineOutput`
- **Result**: `Task<ApiResult<GetEnabledBaselineOutput, GetEnabledBaselineError>> GetEnabledBaselineAsResult(GetEnabledBaselineOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetEnabledBaselineError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetEnabledBaselineOperationRequest` | `src/AmazonControlTower/Requests/Baselines/GetEnabledBaselineOperationRequest.cs` |
| `GetEnabledBaselineRequest` | `src/AmazonControlTower/Models/GetEnabledBaselineRequest.cs` |
| `GetEnabledBaselineOutput` | `src/AmazonControlTower/Models/GetEnabledBaselineOutput.cs` |
| `GetEnabledBaselineError` | `src/AmazonControlTower/Errors/GetEnabledBaselineError.cs` |
| `ValidationExceptionModel` | `src/AmazonControlTower/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonControlTower/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonControlTower/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonControlTower/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonControlTower/Models/InternalServerException.cs` |

### ListBaselines

- **Auth**: `options.Sigv4`
- **Signature**: `ListBaselines(ListBaselinesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListBaselinesOutput`
- **Result**: `Task<ApiResult<ListBaselinesOutput, ListBaselinesError>> ListBaselinesAsResult(ListBaselinesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListBaselinesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListBaselinesOperationRequest` | `src/AmazonControlTower/Requests/Baselines/ListBaselinesOperationRequest.cs` |
| `ListBaselinesRequest` | `src/AmazonControlTower/Models/ListBaselinesRequest.cs` |
| `ListBaselinesOutput` | `src/AmazonControlTower/Models/ListBaselinesOutput.cs` |
| `ListBaselinesError` | `src/AmazonControlTower/Errors/ListBaselinesError.cs` |
| `ValidationExceptionModel` | `src/AmazonControlTower/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonControlTower/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonControlTower/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonControlTower/Models/InternalServerException.cs` |

### ListEnabledBaselines

- **Auth**: `options.Sigv4`
- **Signature**: `ListEnabledBaselines(ListEnabledBaselinesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListEnabledBaselinesOutput`
- **Result**: `Task<ApiResult<ListEnabledBaselinesOutput, ListEnabledBaselinesError>> ListEnabledBaselinesAsResult(ListEnabledBaselinesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListEnabledBaselinesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListEnabledBaselinesOperationRequest` | `src/AmazonControlTower/Requests/Baselines/ListEnabledBaselinesOperationRequest.cs` |
| `ListEnabledBaselinesRequest` | `src/AmazonControlTower/Models/ListEnabledBaselinesRequest.cs` |
| `ListEnabledBaselinesOutput` | `src/AmazonControlTower/Models/ListEnabledBaselinesOutput.cs` |
| `ListEnabledBaselinesError` | `src/AmazonControlTower/Errors/ListEnabledBaselinesError.cs` |
| `ValidationExceptionModel` | `src/AmazonControlTower/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonControlTower/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonControlTower/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonControlTower/Models/InternalServerException.cs` |

### ResetEnabledBaseline

- **Auth**: `options.Sigv4`
- **Signature**: `ResetEnabledBaseline(ResetEnabledBaselineOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ResetEnabledBaselineOutput`
- **Result**: `Task<ApiResult<ResetEnabledBaselineOutput, ResetEnabledBaselineError>> ResetEnabledBaselineAsResult(ResetEnabledBaselineOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ResetEnabledBaselineError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ResetEnabledBaselineOperationRequest` | `src/AmazonControlTower/Requests/Baselines/ResetEnabledBaselineOperationRequest.cs` |
| `ResetEnabledBaselineRequest` | `src/AmazonControlTower/Models/ResetEnabledBaselineRequest.cs` |
| `ResetEnabledBaselineOutput` | `src/AmazonControlTower/Models/ResetEnabledBaselineOutput.cs` |
| `ResetEnabledBaselineError` | `src/AmazonControlTower/Errors/ResetEnabledBaselineError.cs` |
| `ValidationExceptionModel` | `src/AmazonControlTower/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonControlTower/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonControlTower/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonControlTower/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonControlTower/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonControlTower/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonControlTower/Models/InternalServerException.cs` |

### UpdateEnabledBaseline

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateEnabledBaseline(UpdateEnabledBaselineOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `UpdateEnabledBaselineOutput`
- **Result**: `Task<ApiResult<UpdateEnabledBaselineOutput, UpdateEnabledBaselineError>> UpdateEnabledBaselineAsResult(UpdateEnabledBaselineOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateEnabledBaselineError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateEnabledBaselineOperationRequest` | `src/AmazonControlTower/Requests/Baselines/UpdateEnabledBaselineOperationRequest.cs` |
| `UpdateEnabledBaselineRequest` | `src/AmazonControlTower/Models/UpdateEnabledBaselineRequest.cs` |
| `UpdateEnabledBaselineOutput` | `src/AmazonControlTower/Models/UpdateEnabledBaselineOutput.cs` |
| `UpdateEnabledBaselineError` | `src/AmazonControlTower/Errors/UpdateEnabledBaselineError.cs` |
| `ValidationExceptionModel` | `src/AmazonControlTower/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonControlTower/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonControlTower/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonControlTower/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonControlTower/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonControlTower/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonControlTower/Models/InternalServerException.cs` |


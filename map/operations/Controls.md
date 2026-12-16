<!-- Generated file — do not edit; regenerated with the SDK. -->

# Controls — operations

Accessor: `client.Controls` · Source: `src/AmazonControlTower/Api/Controls.cs` · 8 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DisableControl

- **Auth**: `options.Sigv4`
- **Signature**: `DisableControl(DisableControlOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DisableControlOutput`
- **Result**: `Task<ApiResult<DisableControlOutput, DisableControlError>> DisableControlAsResult(DisableControlOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisableControlError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisableControlOperationRequest` | `src/AmazonControlTower/Requests/Controls/DisableControlOperationRequest.cs` |
| `DisableControlRequest` | `src/AmazonControlTower/Models/DisableControlRequest.cs` |
| `DisableControlOutput` | `src/AmazonControlTower/Models/DisableControlOutput.cs` |
| `DisableControlError` | `src/AmazonControlTower/Errors/DisableControlError.cs` |
| `ValidationExceptionModel` | `src/AmazonControlTower/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonControlTower/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonControlTower/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonControlTower/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonControlTower/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonControlTower/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonControlTower/Models/InternalServerException.cs` |

### EnableControl

- **Auth**: `options.Sigv4`
- **Signature**: `EnableControl(EnableControlOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `EnableControlOutput`
- **Result**: `Task<ApiResult<EnableControlOutput, EnableControlError>> EnableControlAsResult(EnableControlOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<EnableControlError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `EnableControlOperationRequest` | `src/AmazonControlTower/Requests/Controls/EnableControlOperationRequest.cs` |
| `EnableControlRequest` | `src/AmazonControlTower/Models/EnableControlRequest.cs` |
| `EnableControlOutput` | `src/AmazonControlTower/Models/EnableControlOutput.cs` |
| `EnableControlError` | `src/AmazonControlTower/Errors/EnableControlError.cs` |
| `ValidationExceptionModel` | `src/AmazonControlTower/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonControlTower/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonControlTower/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonControlTower/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonControlTower/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonControlTower/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonControlTower/Models/InternalServerException.cs` |

### GetControlOperation

- **Auth**: `options.Sigv4`
- **Signature**: `GetControlOperation(GetControlOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetControlOperationOutput`
- **Result**: `Task<ApiResult<GetControlOperationOutput, GetControlOperationError>> GetControlOperationAsResult(GetControlOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetControlOperationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetControlOperationRequest` | `src/AmazonControlTower/Requests/Controls/GetControlOperationRequest.cs` |
| `DisableControlOutput` | `src/AmazonControlTower/Models/DisableControlOutput.cs` |
| `GetControlOperationOutput` | `src/AmazonControlTower/Models/GetControlOperationOutput.cs` |
| `GetControlOperationError` | `src/AmazonControlTower/Errors/GetControlOperationError.cs` |
| `ValidationExceptionModel` | `src/AmazonControlTower/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonControlTower/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonControlTower/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonControlTower/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonControlTower/Models/InternalServerException.cs` |

### GetEnabledControl

- **Auth**: `options.Sigv4`
- **Signature**: `GetEnabledControl(GetEnabledControlOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetEnabledControlOutput`
- **Result**: `Task<ApiResult<GetEnabledControlOutput, GetEnabledControlError>> GetEnabledControlAsResult(GetEnabledControlOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetEnabledControlError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetEnabledControlOperationRequest` | `src/AmazonControlTower/Requests/Controls/GetEnabledControlOperationRequest.cs` |
| `GetEnabledControlRequest` | `src/AmazonControlTower/Models/GetEnabledControlRequest.cs` |
| `GetEnabledControlOutput` | `src/AmazonControlTower/Models/GetEnabledControlOutput.cs` |
| `GetEnabledControlError` | `src/AmazonControlTower/Errors/GetEnabledControlError.cs` |
| `ValidationExceptionModel` | `src/AmazonControlTower/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonControlTower/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonControlTower/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonControlTower/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonControlTower/Models/InternalServerException.cs` |

### ListControlOperations

- **Auth**: `options.Sigv4`
- **Signature**: `ListControlOperations(ListControlOperationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListControlOperationsOutput`
- **Result**: `Task<ApiResult<ListControlOperationsOutput, ListControlOperationsError>> ListControlOperationsAsResult(ListControlOperationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListControlOperationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListControlOperationsOperationRequest` | `src/AmazonControlTower/Requests/Controls/ListControlOperationsOperationRequest.cs` |
| `ListControlOperationsRequest` | `src/AmazonControlTower/Models/ListControlOperationsRequest.cs` |
| `ListControlOperationsOutput` | `src/AmazonControlTower/Models/ListControlOperationsOutput.cs` |
| `ListControlOperationsError` | `src/AmazonControlTower/Errors/ListControlOperationsError.cs` |
| `ValidationExceptionModel` | `src/AmazonControlTower/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonControlTower/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonControlTower/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonControlTower/Models/InternalServerException.cs` |

### ListEnabledControls

- **Auth**: `options.Sigv4`
- **Signature**: `ListEnabledControls(ListEnabledControlsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListEnabledControlsOutput`
- **Result**: `Task<ApiResult<ListEnabledControlsOutput, ListEnabledControlsError>> ListEnabledControlsAsResult(ListEnabledControlsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListEnabledControlsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListEnabledControlsOperationRequest` | `src/AmazonControlTower/Requests/Controls/ListEnabledControlsOperationRequest.cs` |
| `ListEnabledControlsRequest` | `src/AmazonControlTower/Models/ListEnabledControlsRequest.cs` |
| `ListEnabledControlsOutput` | `src/AmazonControlTower/Models/ListEnabledControlsOutput.cs` |
| `ListEnabledControlsError` | `src/AmazonControlTower/Errors/ListEnabledControlsError.cs` |
| `ValidationExceptionModel` | `src/AmazonControlTower/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonControlTower/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonControlTower/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonControlTower/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonControlTower/Models/InternalServerException.cs` |

### ResetEnabledControl

- **Auth**: `options.Sigv4`
- **Signature**: `ResetEnabledControl(ResetEnabledControlOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ResetEnabledControlOutput`
- **Result**: `Task<ApiResult<ResetEnabledControlOutput, ResetEnabledControlError>> ResetEnabledControlAsResult(ResetEnabledControlOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ResetEnabledControlError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ResetEnabledControlOperationRequest` | `src/AmazonControlTower/Requests/Controls/ResetEnabledControlOperationRequest.cs` |
| `ResetEnabledControlRequest` | `src/AmazonControlTower/Models/ResetEnabledControlRequest.cs` |
| `ResetEnabledControlOutput` | `src/AmazonControlTower/Models/ResetEnabledControlOutput.cs` |
| `ResetEnabledControlError` | `src/AmazonControlTower/Errors/ResetEnabledControlError.cs` |
| `ValidationExceptionModel` | `src/AmazonControlTower/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonControlTower/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonControlTower/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonControlTower/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonControlTower/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonControlTower/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonControlTower/Models/InternalServerException.cs` |

### UpdateEnabledControl

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateEnabledControl(UpdateEnabledControlOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `UpdateEnabledControlOutput`
- **Result**: `Task<ApiResult<UpdateEnabledControlOutput, UpdateEnabledControlError>> UpdateEnabledControlAsResult(UpdateEnabledControlOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateEnabledControlError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateEnabledControlOperationRequest` | `src/AmazonControlTower/Requests/Controls/UpdateEnabledControlOperationRequest.cs` |
| `UpdateEnabledControlRequest` | `src/AmazonControlTower/Models/UpdateEnabledControlRequest.cs` |
| `UpdateEnabledControlOutput` | `src/AmazonControlTower/Models/UpdateEnabledControlOutput.cs` |
| `UpdateEnabledControlError` | `src/AmazonControlTower/Errors/UpdateEnabledControlError.cs` |
| `ValidationExceptionModel` | `src/AmazonControlTower/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonControlTower/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonControlTower/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonControlTower/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonControlTower/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonControlTower/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonControlTower/Models/InternalServerException.cs` |


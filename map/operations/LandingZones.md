<!-- Generated file — do not edit; regenerated with the SDK. -->

# LandingZones — operations

Accessor: `client.LandingZones` · Source: `src/AmazonControlTower/Api/LandingZones.cs` · 8 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateLandingZone

- **Auth**: `options.Sigv4`
- **Signature**: `CreateLandingZone(CreateLandingZoneOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateLandingZoneOutput`
- **Result**: `Task<ApiResult<CreateLandingZoneOutput, CreateLandingZoneError>> CreateLandingZoneAsResult(CreateLandingZoneOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateLandingZoneError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateLandingZoneOperationRequest` | `src/AmazonControlTower/Requests/LandingZones/CreateLandingZoneOperationRequest.cs` |
| `CreateLandingzoneRequest` | `src/AmazonControlTower/Models/CreateLandingzoneRequest.cs` |
| `CreateLandingZoneOutput` | `src/AmazonControlTower/Models/CreateLandingZoneOutput.cs` |
| `CreateLandingZoneError` | `src/AmazonControlTower/Errors/CreateLandingZoneError.cs` |
| `ValidationExceptionModel` | `src/AmazonControlTower/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonControlTower/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonControlTower/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonControlTower/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonControlTower/Models/InternalServerException.cs` |

### DeleteLandingZone

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteLandingZone(DeleteLandingZoneOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DeleteLandingZoneOutput`
- **Result**: `Task<ApiResult<DeleteLandingZoneOutput, DeleteLandingZoneError>> DeleteLandingZoneAsResult(DeleteLandingZoneOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteLandingZoneError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteLandingZoneOperationRequest` | `src/AmazonControlTower/Requests/LandingZones/DeleteLandingZoneOperationRequest.cs` |
| `DeleteLandingzoneRequest` | `src/AmazonControlTower/Models/DeleteLandingzoneRequest.cs` |
| `DeleteLandingZoneOutput` | `src/AmazonControlTower/Models/DeleteLandingZoneOutput.cs` |
| `DeleteLandingZoneError` | `src/AmazonControlTower/Errors/DeleteLandingZoneError.cs` |
| `ValidationExceptionModel` | `src/AmazonControlTower/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonControlTower/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonControlTower/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonControlTower/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonControlTower/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonControlTower/Models/InternalServerException.cs` |

### GetLandingZone

- **Auth**: `options.Sigv4`
- **Signature**: `GetLandingZone(GetLandingZoneRequest1 request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetLandingZoneOutput`
- **Result**: `Task<ApiResult<GetLandingZoneOutput, GetLandingZoneError>> GetLandingZoneAsResult(GetLandingZoneRequest1 request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetLandingZoneError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLandingZoneRequest1` | `src/AmazonControlTower/Requests/LandingZones/GetLandingZoneRequest1.cs` |
| `GetLandingzoneRequest` | `src/AmazonControlTower/Models/GetLandingzoneRequest.cs` |
| `GetLandingZoneOutput` | `src/AmazonControlTower/Models/GetLandingZoneOutput.cs` |
| `GetLandingZoneError` | `src/AmazonControlTower/Errors/GetLandingZoneError.cs` |
| `ValidationExceptionModel` | `src/AmazonControlTower/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonControlTower/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonControlTower/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonControlTower/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonControlTower/Models/InternalServerException.cs` |

### GetLandingZoneOperation

- **Auth**: `options.Sigv4`
- **Signature**: `GetLandingZoneOperation(GetLandingZoneOperationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetLandingZoneOperationOutput`
- **Result**: `Task<ApiResult<GetLandingZoneOperationOutput, GetLandingZoneOperationError>> GetLandingZoneOperationAsResult(GetLandingZoneOperationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetLandingZoneOperationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLandingZoneOperationOperationRequest` | `src/AmazonControlTower/Requests/LandingZones/GetLandingZoneOperationOperationRequest.cs` |
| `GetLandingzoneOperationRequest` | `src/AmazonControlTower/Models/GetLandingzoneOperationRequest.cs` |
| `GetLandingZoneOperationOutput` | `src/AmazonControlTower/Models/GetLandingZoneOperationOutput.cs` |
| `GetLandingZoneOperationError` | `src/AmazonControlTower/Errors/GetLandingZoneOperationError.cs` |
| `ValidationExceptionModel` | `src/AmazonControlTower/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonControlTower/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonControlTower/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonControlTower/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonControlTower/Models/InternalServerException.cs` |

### ListLandingZoneOperations

- **Auth**: `options.Sigv4`
- **Signature**: `ListLandingZoneOperations(ListLandingZoneOperationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListLandingZoneOperationsOutput`
- **Result**: `Task<ApiResult<ListLandingZoneOperationsOutput, ListLandingZoneOperationsError>> ListLandingZoneOperationsAsResult(ListLandingZoneOperationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListLandingZoneOperationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListLandingZoneOperationsOperationRequest` | `src/AmazonControlTower/Requests/LandingZones/ListLandingZoneOperationsOperationRequest.cs` |
| `ListLandingzoneOperationsRequest` | `src/AmazonControlTower/Models/ListLandingzoneOperationsRequest.cs` |
| `ListLandingZoneOperationsOutput` | `src/AmazonControlTower/Models/ListLandingZoneOperationsOutput.cs` |
| `ListLandingZoneOperationsError` | `src/AmazonControlTower/Errors/ListLandingZoneOperationsError.cs` |
| `ValidationExceptionModel` | `src/AmazonControlTower/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonControlTower/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonControlTower/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonControlTower/Models/InternalServerException.cs` |

### ListLandingZones

- **Auth**: `options.Sigv4`
- **Signature**: `ListLandingZones(ListLandingZonesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListLandingZonesOutput`
- **Result**: `Task<ApiResult<ListLandingZonesOutput, ListLandingZonesError>> ListLandingZonesAsResult(ListLandingZonesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListLandingZonesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListLandingZonesOperationRequest` | `src/AmazonControlTower/Requests/LandingZones/ListLandingZonesOperationRequest.cs` |
| `ListLandingzonesRequest` | `src/AmazonControlTower/Models/ListLandingzonesRequest.cs` |
| `ListLandingZonesOutput` | `src/AmazonControlTower/Models/ListLandingZonesOutput.cs` |
| `ListLandingZonesError` | `src/AmazonControlTower/Errors/ListLandingZonesError.cs` |
| `ValidationExceptionModel` | `src/AmazonControlTower/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonControlTower/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonControlTower/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonControlTower/Models/InternalServerException.cs` |

### ResetLandingZone

- **Auth**: `options.Sigv4`
- **Signature**: `ResetLandingZone(ResetLandingZoneOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ResetLandingZoneOutput`
- **Result**: `Task<ApiResult<ResetLandingZoneOutput, ResetLandingZoneError>> ResetLandingZoneAsResult(ResetLandingZoneOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ResetLandingZoneError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ResetLandingZoneOperationRequest` | `src/AmazonControlTower/Requests/LandingZones/ResetLandingZoneOperationRequest.cs` |
| `ResetLandingzoneRequest` | `src/AmazonControlTower/Models/ResetLandingzoneRequest.cs` |
| `ResetLandingZoneOutput` | `src/AmazonControlTower/Models/ResetLandingZoneOutput.cs` |
| `ResetLandingZoneError` | `src/AmazonControlTower/Errors/ResetLandingZoneError.cs` |
| `ValidationExceptionModel` | `src/AmazonControlTower/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonControlTower/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonControlTower/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonControlTower/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonControlTower/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonControlTower/Models/InternalServerException.cs` |

### UpdateLandingZone

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateLandingZone(UpdateLandingZoneOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `UpdateLandingZoneOutput`
- **Result**: `Task<ApiResult<UpdateLandingZoneOutput, UpdateLandingZoneError>> UpdateLandingZoneAsResult(UpdateLandingZoneOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateLandingZoneError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateLandingZoneOperationRequest` | `src/AmazonControlTower/Requests/LandingZones/UpdateLandingZoneOperationRequest.cs` |
| `UpdateLandingzoneRequest` | `src/AmazonControlTower/Models/UpdateLandingzoneRequest.cs` |
| `UpdateLandingZoneOutput` | `src/AmazonControlTower/Models/UpdateLandingZoneOutput.cs` |
| `UpdateLandingZoneError` | `src/AmazonControlTower/Errors/UpdateLandingZoneError.cs` |
| `ValidationExceptionModel` | `src/AmazonControlTower/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonControlTower/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonControlTower/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonControlTower/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonControlTower/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonControlTower/Models/InternalServerException.cs` |


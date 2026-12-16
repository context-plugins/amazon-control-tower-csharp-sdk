using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonControlTower.Core;
using AmazonControlTower.Core.Exceptions;
using AmazonControlTower.Core.Models;
using AmazonControlTower.Core.Request;
using AmazonControlTower.Core.Response;
using AmazonControlTower.Errors;
using AmazonControlTower.Models;
using AmazonControlTower.Requests.LandingZones;

namespace AmazonControlTower.Api;

public sealed class LandingZones
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal LandingZones(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Landing Zone
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateLandingZoneOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateLandingZoneError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new landing zone. This API call starts an asynchronous operation that creates and configures a landing zone, based on the parameters specified in the manifest JSON file.
    /// </remarks>
    public Task<CreateLandingZoneOutput> CreateLandingZone(CreateLandingZoneOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/create-landingzone"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateLandingZoneOutput>(),
            CreateLandingZoneError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Landing Zone
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateLandingZoneOutput"/> of <see cref="CreateLandingZoneError"/> instance.</returns>
    /// <remarks>
    /// Creates a new landing zone. This API call starts an asynchronous operation that creates and configures a landing zone, based on the parameters specified in the manifest JSON file.
    /// </remarks>
    public Task<ApiResult<CreateLandingZoneOutput, CreateLandingZoneError>> CreateLandingZoneAsResult(CreateLandingZoneOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/create-landingzone"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateLandingZoneOutput>(),
            CreateLandingZoneError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Landing Zone
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteLandingZoneOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteLandingZoneError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Decommissions a landing zone. This API call starts an asynchronous operation that deletes Amazon Web Services Control Tower resources deployed in accounts managed by Amazon Web Services Control Tower. Decommissioning a landing zone is a process with significant consequences, and it cannot be undone. We strongly recommend that you perform this decommissioning process only if you intend to stop using your landing zone.
    /// </remarks>
    public Task<DeleteLandingZoneOutput> DeleteLandingZone(DeleteLandingZoneOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/delete-landingzone"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DeleteLandingZoneOutput>(),
            DeleteLandingZoneError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Landing Zone
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteLandingZoneOutput"/> of <see cref="DeleteLandingZoneError"/> instance.</returns>
    /// <remarks>
    /// Decommissions a landing zone. This API call starts an asynchronous operation that deletes Amazon Web Services Control Tower resources deployed in accounts managed by Amazon Web Services Control Tower. Decommissioning a landing zone is a process with significant consequences, and it cannot be undone. We strongly recommend that you perform this decommissioning process only if you intend to stop using your landing zone.
    /// </remarks>
    public Task<ApiResult<DeleteLandingZoneOutput, DeleteLandingZoneError>> DeleteLandingZoneAsResult(DeleteLandingZoneOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/delete-landingzone"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DeleteLandingZoneOutput>(),
            DeleteLandingZoneError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Landing Zone
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetLandingZoneOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetLandingZoneError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns details about the landing zone. Displays a message in case of error.
    /// </remarks>
    public Task<GetLandingZoneOutput> GetLandingZone(GetLandingZoneRequest1 request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/get-landingzone"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetLandingZoneOutput>(),
            GetLandingZoneError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Landing Zone
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetLandingZoneOutput"/> of <see cref="GetLandingZoneError"/> instance.</returns>
    /// <remarks>
    /// Returns details about the landing zone. Displays a message in case of error.
    /// </remarks>
    public Task<ApiResult<GetLandingZoneOutput, GetLandingZoneError>> GetLandingZoneAsResult(GetLandingZoneRequest1 request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/get-landingzone"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetLandingZoneOutput>(),
            GetLandingZoneError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Landing Zone Operation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetLandingZoneOperationOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetLandingZoneOperationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the status of the specified landing zone operation. Details for an operation are available for 90 days.
    /// </remarks>
    public Task<GetLandingZoneOperationOutput> GetLandingZoneOperation(GetLandingZoneOperationOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/get-landingzone-operation"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetLandingZoneOperationOutput>(),
            GetLandingZoneOperationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Landing Zone Operation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetLandingZoneOperationOutput"/> of <see cref="GetLandingZoneOperationError"/> instance.</returns>
    /// <remarks>
    /// Returns the status of the specified landing zone operation. Details for an operation are available for 90 days.
    /// </remarks>
    public Task<ApiResult<GetLandingZoneOperationOutput, GetLandingZoneOperationError>> GetLandingZoneOperationAsResult(GetLandingZoneOperationOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/get-landingzone-operation"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetLandingZoneOperationOutput>(),
            GetLandingZoneOperationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Landing Zone Operations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListLandingZoneOperationsOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListLandingZoneOperationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all landing zone operations from the past 90 days. Results are sorted by time, with the most recent operation first.
    /// </remarks>
    public Task<ListLandingZoneOperationsOutput> ListLandingZoneOperations(ListLandingZoneOperationsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/list-landingzone-operations"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListLandingZoneOperationsOutput>(),
            ListLandingZoneOperationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Landing Zone Operations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListLandingZoneOperationsOutput"/> of <see cref="ListLandingZoneOperationsError"/> instance.</returns>
    /// <remarks>
    /// Lists all landing zone operations from the past 90 days. Results are sorted by time, with the most recent operation first.
    /// </remarks>
    public Task<ApiResult<ListLandingZoneOperationsOutput, ListLandingZoneOperationsError>> ListLandingZoneOperationsAsResult(ListLandingZoneOperationsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/list-landingzone-operations"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListLandingZoneOperationsOutput>(),
            ListLandingZoneOperationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Landing Zones
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListLandingZonesOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListLandingZonesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the landing zone ARN for the landing zone deployed in your managed account. This API also creates an ARN for existing accounts that do not yet have a landing zone ARN. Returns one landing zone ARN.
    /// </remarks>
    public Task<ListLandingZonesOutput> ListLandingZones(ListLandingZonesOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/list-landingzones"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListLandingZonesOutput>(),
            ListLandingZonesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Landing Zones
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListLandingZonesOutput"/> of <see cref="ListLandingZonesError"/> instance.</returns>
    /// <remarks>
    /// Returns the landing zone ARN for the landing zone deployed in your managed account. This API also creates an ARN for existing accounts that do not yet have a landing zone ARN. Returns one landing zone ARN.
    /// </remarks>
    public Task<ApiResult<ListLandingZonesOutput, ListLandingZonesError>> ListLandingZonesAsResult(ListLandingZonesOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/list-landingzones"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListLandingZonesOutput>(),
            ListLandingZonesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Reset Landing Zone
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ResetLandingZoneOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ResetLandingZoneError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This API call resets a landing zone. It starts an asynchronous operation that resets the landing zone to the parameters specified in the original configuration, which you specified in the manifest file. Nothing in the manifest file's original landing zone configuration is changed during the reset process, by default. This API is not the same as a rollback of a landing zone version, which is not a supported operation.
    /// </remarks>
    public Task<ResetLandingZoneOutput> ResetLandingZone(ResetLandingZoneOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/reset-landingzone"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ResetLandingZoneOutput>(),
            ResetLandingZoneError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Reset Landing Zone
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ResetLandingZoneOutput"/> of <see cref="ResetLandingZoneError"/> instance.</returns>
    /// <remarks>
    /// This API call resets a landing zone. It starts an asynchronous operation that resets the landing zone to the parameters specified in the original configuration, which you specified in the manifest file. Nothing in the manifest file's original landing zone configuration is changed during the reset process, by default. This API is not the same as a rollback of a landing zone version, which is not a supported operation.
    /// </remarks>
    public Task<ApiResult<ResetLandingZoneOutput, ResetLandingZoneError>> ResetLandingZoneAsResult(ResetLandingZoneOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/reset-landingzone"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ResetLandingZoneOutput>(),
            ResetLandingZoneError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Landing Zone
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateLandingZoneOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateLandingZoneError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This API call updates the landing zone. It starts an asynchronous operation that updates the landing zone based on the new landing zone version, or on the changed parameters specified in the updated manifest file.
    /// </remarks>
    public Task<UpdateLandingZoneOutput> UpdateLandingZone(UpdateLandingZoneOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/update-landingzone"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateLandingZoneOutput>(),
            UpdateLandingZoneError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Landing Zone
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateLandingZoneOutput"/> of <see cref="UpdateLandingZoneError"/> instance.</returns>
    /// <remarks>
    /// This API call updates the landing zone. It starts an asynchronous operation that updates the landing zone based on the new landing zone version, or on the changed parameters specified in the updated manifest file.
    /// </remarks>
    public Task<ApiResult<UpdateLandingZoneOutput, UpdateLandingZoneError>> UpdateLandingZoneAsResult(UpdateLandingZoneOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/update-landingzone"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateLandingZoneOutput>(),
            UpdateLandingZoneError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}

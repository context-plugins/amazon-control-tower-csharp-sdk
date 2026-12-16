# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and every operation's `…AsResult` sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonControlTowerClient](src/AmazonControlTower/AmazonControlTowerClient.cs)

## Baselines

> Source: [Baselines](src/AmazonControlTower/Api/Baselines.cs)

<details>
<summary><code>Task&lt;DisableBaselineOutput&gt; DisableBaseline(DisableBaselineOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disable an EnabledBaseline resource on the specified Target. This API starts an asynchronous operation to remove all resources deployed as part of the baseline enablement. The resource will vary depending on the enabled baseline. For usage examples, see the Amazon Web Services Control Tower User Guide .

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Baselines.DisableBaseline(new DisableBaselineOperationRequest());
    // TODO: Handle 'response' of type DisableBaselineOutput
}
catch (ApiException<DisableBaselineError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Baselines.DisableBaselineAsResult(new DisableBaselineOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DisableBaselineOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisableBaselineOperationRequest](src/AmazonControlTower/Requests/Baselines/DisableBaselineOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DisableBaselineOutput](src/AmazonControlTower/Models/DisableBaselineOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonControlTower/Core/Exceptions/ApiException.cs)&lt;[DisableBaselineError](src/AmazonControlTower/Errors/DisableBaselineError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DisableBaselineOutput, DisableBaselineError&gt;&gt; DisableBaselineAsResult(DisableBaselineOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;EnableBaselineOutput&gt; EnableBaseline(EnableBaselineOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Enable (apply) a Baseline to a Target. This API starts an asynchronous operation to deploy resources specified by the Baseline to the specified Target. For usage examples, see the Amazon Web Services Control Tower User Guide .

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Baselines.EnableBaseline(new EnableBaselineOperationRequest());
    // TODO: Handle 'response' of type EnableBaselineOutput
}
catch (ApiException<EnableBaselineError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Baselines.EnableBaselineAsResult(new EnableBaselineOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type EnableBaselineOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[EnableBaselineOperationRequest](src/AmazonControlTower/Requests/Baselines/EnableBaselineOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[EnableBaselineOutput](src/AmazonControlTower/Models/EnableBaselineOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonControlTower/Core/Exceptions/ApiException.cs)&lt;[EnableBaselineError](src/AmazonControlTower/Errors/EnableBaselineError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;EnableBaselineOutput, EnableBaselineError&gt;&gt; EnableBaselineAsResult(EnableBaselineOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetBaselineOutput&gt; GetBaseline(GetBaselineRequest1 request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve details about an existing Baseline resource by specifying its identifier. For usage examples, see the Amazon Web Services Control Tower User Guide .

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Baselines.GetBaseline(new GetBaselineRequest1());
    // TODO: Handle 'response' of type GetBaselineOutput
}
catch (ApiException<GetBaselineError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Baselines.GetBaselineAsResult(new GetBaselineRequest1());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetBaselineOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetBaselineRequest1](src/AmazonControlTower/Requests/Baselines/GetBaselineRequest1.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetBaselineOutput](src/AmazonControlTower/Models/GetBaselineOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonControlTower/Core/Exceptions/ApiException.cs)&lt;[GetBaselineError](src/AmazonControlTower/Errors/GetBaselineError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetBaselineOutput, GetBaselineError&gt;&gt; GetBaselineAsResult(GetBaselineRequest1 request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetBaselineOperationOutput&gt; GetBaselineOperation(GetBaselineOperationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the details of an asynchronous baseline operation, as initiated by any of these APIs: EnableBaseline, DisableBaseline, UpdateEnabledBaseline, ResetEnabledBaseline. A status message is displayed in case of operation failure. For usage examples, see the Amazon Web Services Control Tower User Guide .

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Baselines.GetBaselineOperation(new GetBaselineOperationOperationRequest());
    // TODO: Handle 'response' of type GetBaselineOperationOutput
}
catch (ApiException<GetBaselineOperationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Baselines.GetBaselineOperationAsResult(new GetBaselineOperationOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetBaselineOperationOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetBaselineOperationOperationRequest](src/AmazonControlTower/Requests/Baselines/GetBaselineOperationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetBaselineOperationOutput](src/AmazonControlTower/Models/GetBaselineOperationOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonControlTower/Core/Exceptions/ApiException.cs)&lt;[GetBaselineOperationError](src/AmazonControlTower/Errors/GetBaselineOperationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetBaselineOperationOutput, GetBaselineOperationError&gt;&gt; GetBaselineOperationAsResult(GetBaselineOperationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetEnabledBaselineOutput&gt; GetEnabledBaseline(GetEnabledBaselineOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve details of an EnabledBaseline resource by specifying its identifier.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Baselines.GetEnabledBaseline(new GetEnabledBaselineOperationRequest());
    // TODO: Handle 'response' of type GetEnabledBaselineOutput
}
catch (ApiException<GetEnabledBaselineError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Baselines.GetEnabledBaselineAsResult(new GetEnabledBaselineOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetEnabledBaselineOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetEnabledBaselineOperationRequest](src/AmazonControlTower/Requests/Baselines/GetEnabledBaselineOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetEnabledBaselineOutput](src/AmazonControlTower/Models/GetEnabledBaselineOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonControlTower/Core/Exceptions/ApiException.cs)&lt;[GetEnabledBaselineError](src/AmazonControlTower/Errors/GetEnabledBaselineError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetEnabledBaselineOutput, GetEnabledBaselineError&gt;&gt; GetEnabledBaselineAsResult(GetEnabledBaselineOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListBaselinesOutput&gt; ListBaselines(ListBaselinesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a summary list of all available baselines. For usage examples, see the Amazon Web Services Control Tower User Guide .

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Baselines.ListBaselines(new ListBaselinesOperationRequest());
    // TODO: Handle 'response' of type ListBaselinesOutput
}
catch (ApiException<ListBaselinesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Baselines.ListBaselinesAsResult(new ListBaselinesOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListBaselinesOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListBaselinesOperationRequest](src/AmazonControlTower/Requests/Baselines/ListBaselinesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListBaselinesOutput](src/AmazonControlTower/Models/ListBaselinesOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonControlTower/Core/Exceptions/ApiException.cs)&lt;[ListBaselinesError](src/AmazonControlTower/Errors/ListBaselinesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListBaselinesOutput, ListBaselinesError&gt;&gt; ListBaselinesAsResult(ListBaselinesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListEnabledBaselinesOutput&gt; ListEnabledBaselines(ListEnabledBaselinesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of summaries describing EnabledBaseline resources. You can filter the list by the corresponding Baseline or Target of the EnabledBaseline resources. For usage examples, see the Amazon Web Services Control Tower User Guide .

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Baselines.ListEnabledBaselines(new ListEnabledBaselinesOperationRequest());
    // TODO: Handle 'response' of type ListEnabledBaselinesOutput
}
catch (ApiException<ListEnabledBaselinesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Baselines.ListEnabledBaselinesAsResult(new ListEnabledBaselinesOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListEnabledBaselinesOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListEnabledBaselinesOperationRequest](src/AmazonControlTower/Requests/Baselines/ListEnabledBaselinesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListEnabledBaselinesOutput](src/AmazonControlTower/Models/ListEnabledBaselinesOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonControlTower/Core/Exceptions/ApiException.cs)&lt;[ListEnabledBaselinesError](src/AmazonControlTower/Errors/ListEnabledBaselinesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListEnabledBaselinesOutput, ListEnabledBaselinesError&gt;&gt; ListEnabledBaselinesAsResult(ListEnabledBaselinesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ResetEnabledBaselineOutput&gt; ResetEnabledBaseline(ResetEnabledBaselineOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Re-enables an EnabledBaseline resource. For example, this API can re-apply the existing Baseline after a new member account is moved to the target OU. For usage examples, see the Amazon Web Services Control Tower User Guide .

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Baselines.ResetEnabledBaseline(new ResetEnabledBaselineOperationRequest());
    // TODO: Handle 'response' of type ResetEnabledBaselineOutput
}
catch (ApiException<ResetEnabledBaselineError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Baselines.ResetEnabledBaselineAsResult(new ResetEnabledBaselineOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ResetEnabledBaselineOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ResetEnabledBaselineOperationRequest](src/AmazonControlTower/Requests/Baselines/ResetEnabledBaselineOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ResetEnabledBaselineOutput](src/AmazonControlTower/Models/ResetEnabledBaselineOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonControlTower/Core/Exceptions/ApiException.cs)&lt;[ResetEnabledBaselineError](src/AmazonControlTower/Errors/ResetEnabledBaselineError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ResetEnabledBaselineOutput, ResetEnabledBaselineError&gt;&gt; ResetEnabledBaselineAsResult(ResetEnabledBaselineOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateEnabledBaselineOutput&gt; UpdateEnabledBaseline(UpdateEnabledBaselineOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an EnabledBaseline resource's applied parameters or version. For usage examples, see the Amazon Web Services Control Tower User Guide .

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Baselines.UpdateEnabledBaseline(new UpdateEnabledBaselineOperationRequest());
    // TODO: Handle 'response' of type UpdateEnabledBaselineOutput
}
catch (ApiException<UpdateEnabledBaselineError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Baselines.UpdateEnabledBaselineAsResult(new UpdateEnabledBaselineOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateEnabledBaselineOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateEnabledBaselineOperationRequest](src/AmazonControlTower/Requests/Baselines/UpdateEnabledBaselineOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateEnabledBaselineOutput](src/AmazonControlTower/Models/UpdateEnabledBaselineOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonControlTower/Core/Exceptions/ApiException.cs)&lt;[UpdateEnabledBaselineError](src/AmazonControlTower/Errors/UpdateEnabledBaselineError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateEnabledBaselineOutput, UpdateEnabledBaselineError&gt;&gt; UpdateEnabledBaselineAsResult(UpdateEnabledBaselineOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Controls

> Source: [Controls](src/AmazonControlTower/Api/Controls.cs)

<details>
<summary><code>Task&lt;DisableControlOutput&gt; DisableControl(DisableControlOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API call turns off a control. It starts an asynchronous operation that deletes Amazon Web Services resources on the specified organizational unit and the accounts it contains. The resources will vary according to the control that you specify. For usage examples, see the Controls Reference Guide .

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Controls.DisableControl(new DisableControlOperationRequest());
    // TODO: Handle 'response' of type DisableControlOutput
}
catch (ApiException<DisableControlError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Controls.DisableControlAsResult(new DisableControlOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DisableControlOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisableControlOperationRequest](src/AmazonControlTower/Requests/Controls/DisableControlOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DisableControlOutput](src/AmazonControlTower/Models/DisableControlOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonControlTower/Core/Exceptions/ApiException.cs)&lt;[DisableControlError](src/AmazonControlTower/Errors/DisableControlError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DisableControlOutput, DisableControlError&gt;&gt; DisableControlAsResult(DisableControlOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;EnableControlOutput&gt; EnableControl(EnableControlOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API call activates a control. It starts an asynchronous operation that creates Amazon Web Services resources on the specified organizational unit and the accounts it contains. The resources created will vary according to the control that you specify. For usage examples, see the Controls Reference Guide .

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Controls.EnableControl(new EnableControlOperationRequest());
    // TODO: Handle 'response' of type EnableControlOutput
}
catch (ApiException<EnableControlError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Controls.EnableControlAsResult(new EnableControlOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type EnableControlOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[EnableControlOperationRequest](src/AmazonControlTower/Requests/Controls/EnableControlOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[EnableControlOutput](src/AmazonControlTower/Models/EnableControlOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonControlTower/Core/Exceptions/ApiException.cs)&lt;[EnableControlError](src/AmazonControlTower/Errors/EnableControlError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;EnableControlOutput, EnableControlError&gt;&gt; EnableControlAsResult(EnableControlOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetControlOperationOutput&gt; GetControlOperation(GetControlOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the status of a particular EnableControl or DisableControl operation. Displays a message in case of error. Details for an operation are available for 90 days. For usage examples, see the Controls Reference Guide .

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Controls.GetControlOperation(new GetControlOperationRequest());
    // TODO: Handle 'response' of type GetControlOperationOutput
}
catch (ApiException<GetControlOperationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Controls.GetControlOperationAsResult(new GetControlOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetControlOperationOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetControlOperationRequest](src/AmazonControlTower/Requests/Controls/GetControlOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetControlOperationOutput](src/AmazonControlTower/Models/GetControlOperationOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonControlTower/Core/Exceptions/ApiException.cs)&lt;[GetControlOperationError](src/AmazonControlTower/Errors/GetControlOperationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetControlOperationOutput, GetControlOperationError&gt;&gt; GetControlOperationAsResult(GetControlOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetEnabledControlOutput&gt; GetEnabledControl(GetEnabledControlOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves details about an enabled control. For usage examples, see the Controls Reference Guide .

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Controls.GetEnabledControl(new GetEnabledControlOperationRequest());
    // TODO: Handle 'response' of type GetEnabledControlOutput
}
catch (ApiException<GetEnabledControlError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Controls.GetEnabledControlAsResult(new GetEnabledControlOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetEnabledControlOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetEnabledControlOperationRequest](src/AmazonControlTower/Requests/Controls/GetEnabledControlOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetEnabledControlOutput](src/AmazonControlTower/Models/GetEnabledControlOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonControlTower/Core/Exceptions/ApiException.cs)&lt;[GetEnabledControlError](src/AmazonControlTower/Errors/GetEnabledControlError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetEnabledControlOutput, GetEnabledControlError&gt;&gt; GetEnabledControlAsResult(GetEnabledControlOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListControlOperationsOutput&gt; ListControlOperations(ListControlOperationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides a list of operations in progress or queued. For usage examples, see ListControlOperation examples.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Controls.ListControlOperations(new ListControlOperationsOperationRequest());
    // TODO: Handle 'response' of type ListControlOperationsOutput
}
catch (ApiException<ListControlOperationsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Controls.ListControlOperationsAsResult(new ListControlOperationsOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListControlOperationsOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListControlOperationsOperationRequest](src/AmazonControlTower/Requests/Controls/ListControlOperationsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListControlOperationsOutput](src/AmazonControlTower/Models/ListControlOperationsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonControlTower/Core/Exceptions/ApiException.cs)&lt;[ListControlOperationsError](src/AmazonControlTower/Errors/ListControlOperationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListControlOperationsOutput, ListControlOperationsError&gt;&gt; ListControlOperationsAsResult(ListControlOperationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListEnabledControlsOutput&gt; ListEnabledControls(ListEnabledControlsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the controls enabled by Amazon Web Services Control Tower on the specified organizational unit and the accounts it contains. For usage examples, see the Controls Reference Guide .

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Controls.ListEnabledControls(new ListEnabledControlsOperationRequest());
    // TODO: Handle 'response' of type ListEnabledControlsOutput
}
catch (ApiException<ListEnabledControlsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Controls.ListEnabledControlsAsResult(new ListEnabledControlsOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListEnabledControlsOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListEnabledControlsOperationRequest](src/AmazonControlTower/Requests/Controls/ListEnabledControlsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListEnabledControlsOutput](src/AmazonControlTower/Models/ListEnabledControlsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonControlTower/Core/Exceptions/ApiException.cs)&lt;[ListEnabledControlsError](src/AmazonControlTower/Errors/ListEnabledControlsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListEnabledControlsOutput, ListEnabledControlsError&gt;&gt; ListEnabledControlsAsResult(ListEnabledControlsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ResetEnabledControlOutput&gt; ResetEnabledControl(ResetEnabledControlOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Resets an enabled control. Does not work for controls implemented with SCPs.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Controls.ResetEnabledControl(new ResetEnabledControlOperationRequest());
    // TODO: Handle 'response' of type ResetEnabledControlOutput
}
catch (ApiException<ResetEnabledControlError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Controls.ResetEnabledControlAsResult(new ResetEnabledControlOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ResetEnabledControlOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ResetEnabledControlOperationRequest](src/AmazonControlTower/Requests/Controls/ResetEnabledControlOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ResetEnabledControlOutput](src/AmazonControlTower/Models/ResetEnabledControlOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonControlTower/Core/Exceptions/ApiException.cs)&lt;[ResetEnabledControlError](src/AmazonControlTower/Errors/ResetEnabledControlError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ResetEnabledControlOutput, ResetEnabledControlError&gt;&gt; ResetEnabledControlAsResult(ResetEnabledControlOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateEnabledControlOutput&gt; UpdateEnabledControl(UpdateEnabledControlOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the configuration of an already enabled control. If the enabled control shows an EnablementStatus of SUCCEEDED, supply parameters that are different from the currently configured parameters. Otherwise, Amazon Web Services Control Tower will not accept the request. If the enabled control shows an EnablementStatus of FAILED, Amazon Web Services Control Tower updates the control to match any valid parameters that you supply. If the DriftSummary status for the control shows as DRIFTED, you cannot call this API. Instead, you can update the control by calling the ResetEnabledControl API. Alternatively, you can call DisableControl and then call EnableControl again. Also, you can run an extending governance operation to repair drift. For usage examples, see the Controls Reference Guide .

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Controls.UpdateEnabledControl(new UpdateEnabledControlOperationRequest());
    // TODO: Handle 'response' of type UpdateEnabledControlOutput
}
catch (ApiException<UpdateEnabledControlError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Controls.UpdateEnabledControlAsResult(new UpdateEnabledControlOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateEnabledControlOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateEnabledControlOperationRequest](src/AmazonControlTower/Requests/Controls/UpdateEnabledControlOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateEnabledControlOutput](src/AmazonControlTower/Models/UpdateEnabledControlOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonControlTower/Core/Exceptions/ApiException.cs)&lt;[UpdateEnabledControlError](src/AmazonControlTower/Errors/UpdateEnabledControlError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateEnabledControlOutput, UpdateEnabledControlError&gt;&gt; UpdateEnabledControlAsResult(UpdateEnabledControlOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## LandingZones

> Source: [LandingZones](src/AmazonControlTower/Api/LandingZones.cs)

<details>
<summary><code>Task&lt;CreateLandingZoneOutput&gt; CreateLandingZone(CreateLandingZoneOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new landing zone. This API call starts an asynchronous operation that creates and configures a landing zone, based on the parameters specified in the manifest JSON file.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LandingZones.CreateLandingZone(new CreateLandingZoneOperationRequest());
    // TODO: Handle 'response' of type CreateLandingZoneOutput
}
catch (ApiException<CreateLandingZoneError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LandingZones.CreateLandingZoneAsResult(new CreateLandingZoneOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateLandingZoneOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateLandingZoneOperationRequest](src/AmazonControlTower/Requests/LandingZones/CreateLandingZoneOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateLandingZoneOutput](src/AmazonControlTower/Models/CreateLandingZoneOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonControlTower/Core/Exceptions/ApiException.cs)&lt;[CreateLandingZoneError](src/AmazonControlTower/Errors/CreateLandingZoneError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateLandingZoneOutput, CreateLandingZoneError&gt;&gt; CreateLandingZoneAsResult(CreateLandingZoneOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteLandingZoneOutput&gt; DeleteLandingZone(DeleteLandingZoneOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Decommissions a landing zone. This API call starts an asynchronous operation that deletes Amazon Web Services Control Tower resources deployed in accounts managed by Amazon Web Services Control Tower. Decommissioning a landing zone is a process with significant consequences, and it cannot be undone. We strongly recommend that you perform this decommissioning process only if you intend to stop using your landing zone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LandingZones.DeleteLandingZone(new DeleteLandingZoneOperationRequest());
    // TODO: Handle 'response' of type DeleteLandingZoneOutput
}
catch (ApiException<DeleteLandingZoneError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LandingZones.DeleteLandingZoneAsResult(new DeleteLandingZoneOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteLandingZoneOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteLandingZoneOperationRequest](src/AmazonControlTower/Requests/LandingZones/DeleteLandingZoneOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteLandingZoneOutput](src/AmazonControlTower/Models/DeleteLandingZoneOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonControlTower/Core/Exceptions/ApiException.cs)&lt;[DeleteLandingZoneError](src/AmazonControlTower/Errors/DeleteLandingZoneError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteLandingZoneOutput, DeleteLandingZoneError&gt;&gt; DeleteLandingZoneAsResult(DeleteLandingZoneOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetLandingZoneOutput&gt; GetLandingZone(GetLandingZoneRequest1 request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns details about the landing zone. Displays a message in case of error.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LandingZones.GetLandingZone(new GetLandingZoneRequest1());
    // TODO: Handle 'response' of type GetLandingZoneOutput
}
catch (ApiException<GetLandingZoneError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LandingZones.GetLandingZoneAsResult(new GetLandingZoneRequest1());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetLandingZoneOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLandingZoneRequest1](src/AmazonControlTower/Requests/LandingZones/GetLandingZoneRequest1.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetLandingZoneOutput](src/AmazonControlTower/Models/GetLandingZoneOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonControlTower/Core/Exceptions/ApiException.cs)&lt;[GetLandingZoneError](src/AmazonControlTower/Errors/GetLandingZoneError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetLandingZoneOutput, GetLandingZoneError&gt;&gt; GetLandingZoneAsResult(GetLandingZoneRequest1 request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetLandingZoneOperationOutput&gt; GetLandingZoneOperation(GetLandingZoneOperationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the status of the specified landing zone operation. Details for an operation are available for 90 days.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LandingZones.GetLandingZoneOperation(new GetLandingZoneOperationOperationRequest());
    // TODO: Handle 'response' of type GetLandingZoneOperationOutput
}
catch (ApiException<GetLandingZoneOperationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LandingZones.GetLandingZoneOperationAsResult(new GetLandingZoneOperationOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetLandingZoneOperationOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLandingZoneOperationOperationRequest](src/AmazonControlTower/Requests/LandingZones/GetLandingZoneOperationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetLandingZoneOperationOutput](src/AmazonControlTower/Models/GetLandingZoneOperationOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonControlTower/Core/Exceptions/ApiException.cs)&lt;[GetLandingZoneOperationError](src/AmazonControlTower/Errors/GetLandingZoneOperationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetLandingZoneOperationOutput, GetLandingZoneOperationError&gt;&gt; GetLandingZoneOperationAsResult(GetLandingZoneOperationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListLandingZoneOperationsOutput&gt; ListLandingZoneOperations(ListLandingZoneOperationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all landing zone operations from the past 90 days. Results are sorted by time, with the most recent operation first.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LandingZones.ListLandingZoneOperations(new ListLandingZoneOperationsOperationRequest());
    // TODO: Handle 'response' of type ListLandingZoneOperationsOutput
}
catch (ApiException<ListLandingZoneOperationsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LandingZones.ListLandingZoneOperationsAsResult(
    new ListLandingZoneOperationsOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListLandingZoneOperationsOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListLandingZoneOperationsOperationRequest](src/AmazonControlTower/Requests/LandingZones/ListLandingZoneOperationsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListLandingZoneOperationsOutput](src/AmazonControlTower/Models/ListLandingZoneOperationsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonControlTower/Core/Exceptions/ApiException.cs)&lt;[ListLandingZoneOperationsError](src/AmazonControlTower/Errors/ListLandingZoneOperationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListLandingZoneOperationsOutput, ListLandingZoneOperationsError&gt;&gt; ListLandingZoneOperationsAsResult(ListLandingZoneOperationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListLandingZonesOutput&gt; ListLandingZones(ListLandingZonesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the landing zone ARN for the landing zone deployed in your managed account. This API also creates an ARN for existing accounts that do not yet have a landing zone ARN. Returns one landing zone ARN.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LandingZones.ListLandingZones(new ListLandingZonesOperationRequest());
    // TODO: Handle 'response' of type ListLandingZonesOutput
}
catch (ApiException<ListLandingZonesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LandingZones.ListLandingZonesAsResult(new ListLandingZonesOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListLandingZonesOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListLandingZonesOperationRequest](src/AmazonControlTower/Requests/LandingZones/ListLandingZonesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListLandingZonesOutput](src/AmazonControlTower/Models/ListLandingZonesOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonControlTower/Core/Exceptions/ApiException.cs)&lt;[ListLandingZonesError](src/AmazonControlTower/Errors/ListLandingZonesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListLandingZonesOutput, ListLandingZonesError&gt;&gt; ListLandingZonesAsResult(ListLandingZonesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ResetLandingZoneOutput&gt; ResetLandingZone(ResetLandingZoneOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API call resets a landing zone. It starts an asynchronous operation that resets the landing zone to the parameters specified in the original configuration, which you specified in the manifest file. Nothing in the manifest file's original landing zone configuration is changed during the reset process, by default. This API is not the same as a rollback of a landing zone version, which is not a supported operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LandingZones.ResetLandingZone(new ResetLandingZoneOperationRequest());
    // TODO: Handle 'response' of type ResetLandingZoneOutput
}
catch (ApiException<ResetLandingZoneError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LandingZones.ResetLandingZoneAsResult(new ResetLandingZoneOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ResetLandingZoneOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ResetLandingZoneOperationRequest](src/AmazonControlTower/Requests/LandingZones/ResetLandingZoneOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ResetLandingZoneOutput](src/AmazonControlTower/Models/ResetLandingZoneOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonControlTower/Core/Exceptions/ApiException.cs)&lt;[ResetLandingZoneError](src/AmazonControlTower/Errors/ResetLandingZoneError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ResetLandingZoneOutput, ResetLandingZoneError&gt;&gt; ResetLandingZoneAsResult(ResetLandingZoneOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateLandingZoneOutput&gt; UpdateLandingZone(UpdateLandingZoneOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API call updates the landing zone. It starts an asynchronous operation that updates the landing zone based on the new landing zone version, or on the changed parameters specified in the updated manifest file.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LandingZones.UpdateLandingZone(new UpdateLandingZoneOperationRequest());
    // TODO: Handle 'response' of type UpdateLandingZoneOutput
}
catch (ApiException<UpdateLandingZoneError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LandingZones.UpdateLandingZoneAsResult(new UpdateLandingZoneOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateLandingZoneOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateLandingZoneOperationRequest](src/AmazonControlTower/Requests/LandingZones/UpdateLandingZoneOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateLandingZoneOutput](src/AmazonControlTower/Models/UpdateLandingZoneOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonControlTower/Core/Exceptions/ApiException.cs)&lt;[UpdateLandingZoneError](src/AmazonControlTower/Errors/UpdateLandingZoneError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateLandingZoneOutput, UpdateLandingZoneError&gt;&gt; UpdateLandingZoneAsResult(UpdateLandingZoneOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Tags

> Source: [Tags](src/AmazonControlTower/Api/Tags.cs)

<details>
<summary><code>Task&lt;ListTagsForResourceOutput&gt; ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of tags associated with the resource. For usage examples, see the Controls Reference Guide .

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
    // TODO: Handle 'response' of type ListTagsForResourceOutput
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

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.ListTagsForResourceAsResult(new ListTagsForResourceRequest
{
    ResourceArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListTagsForResourceOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceRequest](src/AmazonControlTower/Requests/Tags/ListTagsForResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTagsForResourceOutput](src/AmazonControlTower/Models/ListTagsForResourceOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonControlTower/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonControlTower/Errors/ListTagsForResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListTagsForResourceOutput, ListTagsForResourceError&gt;&gt; ListTagsForResourceAsResult(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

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

Applies tags to a resource. For usage examples, see the Controls Reference Guide .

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

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.TagResourceAsResult(new TagResourceRequest { ResourceArn = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceRequest](src/AmazonControlTower/Requests/Tags/TagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonControlTower/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonControlTower/Errors/TagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, TagResourceError&gt;&gt; TagResourceAsResult(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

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

Removes tags from a resource. For usage examples, see the Controls Reference Guide .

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

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.UntagResourceAsResult(new UntagResourceRequest
{
    ResourceArn = "some example string",
    TagKeys = ["some example string"],
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceRequest](src/AmazonControlTower/Requests/Tags/UntagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonControlTower/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonControlTower/Errors/UntagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UntagResourceError&gt;&gt; UntagResourceAsResult(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>


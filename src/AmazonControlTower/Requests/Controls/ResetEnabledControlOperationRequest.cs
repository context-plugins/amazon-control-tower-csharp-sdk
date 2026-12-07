using AmazonControlTower.Models;

namespace AmazonControlTower.Requests.Controls;

/// <summary>
/// The inputs of the ResetEnabledControl operation.
/// </summary>
public sealed record ResetEnabledControlOperationRequest
{
    public ResetEnabledControlRequest? Body { get; init; }
}

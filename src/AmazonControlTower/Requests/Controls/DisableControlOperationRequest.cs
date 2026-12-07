using AmazonControlTower.Models;

namespace AmazonControlTower.Requests.Controls;

/// <summary>
/// The inputs of the DisableControl operation.
/// </summary>
public sealed record DisableControlOperationRequest
{
    public DisableControlRequest? Body { get; init; }
}

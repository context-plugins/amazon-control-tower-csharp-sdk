using AmazonControlTower.Models;

namespace AmazonControlTower.Requests.Controls;

/// <summary>
/// The inputs of the EnableControl operation.
/// </summary>
public sealed record EnableControlOperationRequest
{
    public EnableControlRequest? Body { get; init; }
}

using AmazonControlTower.Models;

namespace AmazonControlTower.Requests.Controls;

/// <summary>
/// The inputs of the GetEnabledControl operation.
/// </summary>
public sealed record GetEnabledControlOperationRequest
{
    public GetEnabledControlRequest? Body { get; init; }
}

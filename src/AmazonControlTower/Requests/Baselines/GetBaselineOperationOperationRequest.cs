using AmazonControlTower.Models;

namespace AmazonControlTower.Requests.Baselines;

/// <summary>
/// The inputs of the GetBaselineOperation operation.
/// </summary>
public sealed record GetBaselineOperationOperationRequest
{
    public GetBaselineOperationRequest? Body { get; init; }
}

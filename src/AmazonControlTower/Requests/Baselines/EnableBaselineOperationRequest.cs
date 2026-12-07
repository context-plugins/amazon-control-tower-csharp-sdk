using AmazonControlTower.Models;

namespace AmazonControlTower.Requests.Baselines;

/// <summary>
/// The inputs of the EnableBaseline operation.
/// </summary>
public sealed record EnableBaselineOperationRequest
{
    public EnableBaselineRequest? Body { get; init; }
}

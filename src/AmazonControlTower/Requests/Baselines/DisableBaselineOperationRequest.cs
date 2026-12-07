using AmazonControlTower.Models;

namespace AmazonControlTower.Requests.Baselines;

/// <summary>
/// The inputs of the DisableBaseline operation.
/// </summary>
public sealed record DisableBaselineOperationRequest
{
    public DisableBaselineRequest? Body { get; init; }
}

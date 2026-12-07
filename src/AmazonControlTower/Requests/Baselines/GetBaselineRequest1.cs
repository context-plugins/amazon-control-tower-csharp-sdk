using AmazonControlTower.Models;

namespace AmazonControlTower.Requests.Baselines;

/// <summary>
/// The inputs of the GetBaseline operation.
/// </summary>
public sealed record GetBaselineRequest1
{
    public GetBaselineRequest? Body { get; init; }
}

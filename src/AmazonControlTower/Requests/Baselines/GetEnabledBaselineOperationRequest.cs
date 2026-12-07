using AmazonControlTower.Models;

namespace AmazonControlTower.Requests.Baselines;

/// <summary>
/// The inputs of the GetEnabledBaseline operation.
/// </summary>
public sealed record GetEnabledBaselineOperationRequest
{
    public GetEnabledBaselineRequest? Body { get; init; }
}

using AmazonControlTower.Models;

namespace AmazonControlTower.Requests.Baselines;

/// <summary>
/// The inputs of the ResetEnabledBaseline operation.
/// </summary>
public sealed record ResetEnabledBaselineOperationRequest
{
    public ResetEnabledBaselineRequest? Body { get; init; }
}

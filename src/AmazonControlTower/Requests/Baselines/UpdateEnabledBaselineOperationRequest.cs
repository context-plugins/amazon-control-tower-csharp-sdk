using AmazonControlTower.Models;

namespace AmazonControlTower.Requests.Baselines;

/// <summary>
/// The inputs of the UpdateEnabledBaseline operation.
/// </summary>
public sealed record UpdateEnabledBaselineOperationRequest
{
    public UpdateEnabledBaselineRequest? Body { get; init; }
}

using AmazonControlTower.Models;

namespace AmazonControlTower.Requests.Baselines;

/// <summary>
/// The inputs of the ListEnabledBaselines operation.
/// </summary>
public sealed record ListEnabledBaselinesOperationRequest
{
    public ListEnabledBaselinesRequest? Body { get; init; }
}

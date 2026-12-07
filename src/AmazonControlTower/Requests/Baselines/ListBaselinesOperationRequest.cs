using AmazonControlTower.Models;

namespace AmazonControlTower.Requests.Baselines;

/// <summary>
/// The inputs of the ListBaselines operation.
/// </summary>
public sealed record ListBaselinesOperationRequest
{
    public ListBaselinesRequest? Body { get; init; }
}

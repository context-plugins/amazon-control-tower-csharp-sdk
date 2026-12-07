using AmazonControlTower.Models;

namespace AmazonControlTower.Requests.Controls;

/// <summary>
/// The inputs of the ListEnabledControls operation.
/// </summary>
public sealed record ListEnabledControlsOperationRequest
{
    public ListEnabledControlsRequest? Body { get; init; }
}

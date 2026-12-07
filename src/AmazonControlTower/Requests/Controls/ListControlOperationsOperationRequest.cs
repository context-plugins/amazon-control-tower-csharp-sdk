using AmazonControlTower.Models;

namespace AmazonControlTower.Requests.Controls;

/// <summary>
/// The inputs of the ListControlOperations operation.
/// </summary>
public sealed record ListControlOperationsOperationRequest
{
    public ListControlOperationsRequest? Body { get; init; }
}

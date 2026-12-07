using AmazonControlTower.Models;

namespace AmazonControlTower.Requests.LandingZones;

/// <summary>
/// The inputs of the ListLandingZoneOperations operation.
/// </summary>
public sealed record ListLandingZoneOperationsOperationRequest
{
    public ListLandingzoneOperationsRequest? Body { get; init; }
}

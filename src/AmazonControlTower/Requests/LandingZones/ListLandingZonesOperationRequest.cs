using AmazonControlTower.Models;

namespace AmazonControlTower.Requests.LandingZones;

/// <summary>
/// The inputs of the ListLandingZones operation.
/// </summary>
public sealed record ListLandingZonesOperationRequest
{
    public ListLandingzonesRequest? Body { get; init; }
}

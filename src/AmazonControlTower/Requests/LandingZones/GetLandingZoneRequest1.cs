using AmazonControlTower.Models;

namespace AmazonControlTower.Requests.LandingZones;

/// <summary>
/// The inputs of the GetLandingZone operation.
/// </summary>
public sealed record GetLandingZoneRequest1
{
    public GetLandingzoneRequest? Body { get; init; }
}

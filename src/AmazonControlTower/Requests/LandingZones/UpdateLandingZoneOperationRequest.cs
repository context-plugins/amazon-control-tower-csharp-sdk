using AmazonControlTower.Models;

namespace AmazonControlTower.Requests.LandingZones;

/// <summary>
/// The inputs of the UpdateLandingZone operation.
/// </summary>
public sealed record UpdateLandingZoneOperationRequest
{
    public UpdateLandingzoneRequest? Body { get; init; }
}

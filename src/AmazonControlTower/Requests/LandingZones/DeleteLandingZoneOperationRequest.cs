using AmazonControlTower.Models;

namespace AmazonControlTower.Requests.LandingZones;

/// <summary>
/// The inputs of the DeleteLandingZone operation.
/// </summary>
public sealed record DeleteLandingZoneOperationRequest
{
    public DeleteLandingzoneRequest? Body { get; init; }
}

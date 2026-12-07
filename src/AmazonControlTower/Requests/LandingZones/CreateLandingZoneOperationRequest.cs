using AmazonControlTower.Models;

namespace AmazonControlTower.Requests.LandingZones;

/// <summary>
/// The inputs of the CreateLandingZone operation.
/// </summary>
public sealed record CreateLandingZoneOperationRequest
{
    public CreateLandingzoneRequest? Body { get; init; }
}

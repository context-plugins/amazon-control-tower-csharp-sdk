using AmazonControlTower.Models;

namespace AmazonControlTower.Requests.LandingZones;

/// <summary>
/// The inputs of the ResetLandingZone operation.
/// </summary>
public sealed record ResetLandingZoneOperationRequest
{
    public ResetLandingzoneRequest? Body { get; init; }
}

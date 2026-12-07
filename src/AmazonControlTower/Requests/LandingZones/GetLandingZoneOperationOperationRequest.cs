using AmazonControlTower.Models;

namespace AmazonControlTower.Requests.LandingZones;

/// <summary>
/// The inputs of the GetLandingZoneOperation operation.
/// </summary>
public sealed record GetLandingZoneOperationOperationRequest
{
    public GetLandingzoneOperationRequest? Body { get; init; }
}

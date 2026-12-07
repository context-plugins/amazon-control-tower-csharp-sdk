using System;
using System.Text.Json.Serialization;
using AmazonControlTower.Core.Models;

namespace AmazonControlTower.Models;

public record DeleteLandingzoneRequest
{
    /// <summary>
    /// The unique identifier of the landing zone.
    /// </summary>
    [JsonPropertyName("landingZoneIdentifier")]
    public required string LandingZoneIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

using System;
using System.Text.Json.Serialization;
using AmazonControlTower.Core.Models;

namespace AmazonControlTower.Models;

public record GetLandingZoneOperationOutput
{
    [JsonPropertyName("operationDetails")]
    public required LandingZoneOperationDetail OperationDetails
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

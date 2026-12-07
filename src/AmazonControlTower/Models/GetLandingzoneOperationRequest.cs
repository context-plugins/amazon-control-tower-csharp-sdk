using System;
using System.Text.Json.Serialization;
using AmazonControlTower.Core.Models;

namespace AmazonControlTower.Models;

public record GetLandingzoneOperationRequest
{
    /// <summary>
    /// A unique identifier assigned to a landing zone operation.
    /// </summary>
    [JsonPropertyName("operationIdentifier")]
    public required string OperationIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

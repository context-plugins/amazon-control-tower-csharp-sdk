using System.Text.Json.Serialization;
using AmazonControlTower.Core.Models;
using AmazonControlTower.Models.Enums;

namespace AmazonControlTower.Models;

public record LandingZoneOperationSummary
{
    /// <summary>
    /// The type of the landing zone operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("operationType")]
    public OperationTypeLandingZoneOperationSummary? OperationType { get; init; }

    /// <summary>
    /// The operationIdentifier of the landing zone operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("operationIdentifier")]
    public string? OperationIdentifier { get; init; }

    /// <summary>
    /// The status of the landing zone operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusLandingZoneOperationSummary? Status { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

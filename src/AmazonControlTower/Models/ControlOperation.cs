using System;
using System.Text.Json.Serialization;
using AmazonControlTower.Core.Models;
using AmazonControlTower.Models.Enums;

namespace AmazonControlTower.Models;

public record ControlOperation
{
    /// <summary>
    /// One of ENABLE_CONTROL or DISABLE_CONTROL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("operationType")]
    public OperationTypeAwsControlTowerControlsApi? OperationType { get; init; }

    /// <summary>
    /// The time that the operation began.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startTime")]
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>
    /// The time that the operation finished.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endTime")]
    public DateTimeOffset? EndTime { get; init; }

    /// <summary>
    /// One of IN_PROGRESS, SUCEEDED, or FAILED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusAwsControlTowerControlsApi? Status { get; init; }

    /// <summary>
    /// If the operation result is FAILED, this string contains a message explaining why the operation failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusMessage")]
    public string? StatusMessage { get; init; }

    /// <summary>
    /// The identifier of the specified operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("operationIdentifier")]
    public string? OperationIdentifier { get; init; }

    /// <summary>
    /// The controlIdentifier of the control for the operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("controlIdentifier")]
    public string? ControlIdentifier { get; init; }

    /// <summary>
    /// The target upon which the control operation is working.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetIdentifier")]
    public string? TargetIdentifier { get; init; }

    /// <summary>
    /// The controlIdentifier of the enabled control.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enabledControlIdentifier")]
    public string? EnabledControlIdentifier { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

using System.Text.Json.Serialization;
using AmazonControlTower.Core.Models;
using AmazonControlTower.Models.Enums;

namespace AmazonControlTower.Models;

public record EnablementStatusSummary
{
    /// <summary>
    /// The deployment status of the enabled resource. Valid values: SUCCEEDED: The EnabledControl or EnabledBaseline configuration was deployed successfully. UNDER_CHANGE: The EnabledControl or EnabledBaseline configuration is changing. FAILED: The EnabledControl or EnabledBaseline configuration failed to deploy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusEnablementStatusSummary? Status { get; init; }

    /// <summary>
    /// The last operation identifier for the enabled resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastOperationIdentifier")]
    public string? LastOperationIdentifier { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

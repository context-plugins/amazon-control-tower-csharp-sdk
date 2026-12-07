using System.Text.Json.Serialization;
using AmazonControlTower.Core.Models;

namespace AmazonControlTower.Models;

public record DisableControlRequest
{
    /// <summary>
    /// The ARN of the control. Only Strongly recommended and Elective controls are permitted, with the exception of the Region deny control. For information on how to find the controlIdentifier, see the overview page.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("controlIdentifier")]
    public string? ControlIdentifier { get; init; }

    /// <summary>
    /// The ARN of the organizational unit. For information on how to find the targetIdentifier, see the overview page.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetIdentifier")]
    public string? TargetIdentifier { get; init; }

    /// <summary>
    /// The ARN of the enabled control to be disabled, which uniquely identifies the control instance on the target organizational unit.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enabledControlIdentifier")]
    public string? EnabledControlIdentifier { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

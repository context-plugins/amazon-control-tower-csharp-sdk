using System.Text.Json.Serialization;
using AmazonControlTower.Core.Models;
using AmazonControlTower.Models.Enums;

namespace AmazonControlTower.Models;

public record EnabledBaselineInheritanceDrift
{
    /// <summary>
    /// The inheritance drift status for enabled baselines.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusEnabledBaselineInheritanceDrift? Status { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

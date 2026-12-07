using System.Text.Json.Serialization;
using AmazonControlTower.Core.Models;

namespace AmazonControlTower.Models;

public record GetEnabledBaselineOutput
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enabledBaselineDetails")]
    public EnabledBaselineDetails? EnabledBaselineDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

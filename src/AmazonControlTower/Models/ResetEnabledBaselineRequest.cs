using System;
using System.Text.Json.Serialization;
using AmazonControlTower.Core.Models;

namespace AmazonControlTower.Models;

public record ResetEnabledBaselineRequest
{
    /// <summary>
    /// Specifies the ID of the EnabledBaseline resource to be re-enabled, in ARN format.
    /// </summary>
    [JsonPropertyName("enabledBaselineIdentifier")]
    public required string EnabledBaselineIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

using System;
using System.Text.Json.Serialization;
using AmazonControlTower.Core.Models;

namespace AmazonControlTower.Models;

public record ResetEnabledControlRequest
{
    /// <summary>
    /// The ARN of the enabled control to be reset.
    /// </summary>
    [JsonPropertyName("enabledControlIdentifier")]
    public required string EnabledControlIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

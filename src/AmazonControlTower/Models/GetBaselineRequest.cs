using System;
using System.Text.Json.Serialization;
using AmazonControlTower.Core.Models;

namespace AmazonControlTower.Models;

public record GetBaselineRequest
{
    /// <summary>
    /// The ARN of the Baseline resource to be retrieved.
    /// </summary>
    [JsonPropertyName("baselineIdentifier")]
    public required string BaselineIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

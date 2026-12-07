using System;
using System.Text.Json.Serialization;
using AmazonControlTower.Core.Models;

namespace AmazonControlTower.Models;

public record EnabledBaselineSummary
{
    /// <summary>
    /// The ARN of the EnabledBaseline resource
    /// </summary>
    [JsonPropertyName("arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The specific baseline that is enabled as part of the EnabledBaseline resource.
    /// </summary>
    [JsonPropertyName("baselineIdentifier")]
    public required string BaselineIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The enabled version of the baseline.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("baselineVersion")]
    public string? BaselineVersion { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("driftStatusSummary")]
    public EnabledBaselineDriftStatusSummary? DriftStatusSummary { get; init; }

    /// <summary>
    /// The target upon which the baseline is enabled.
    /// </summary>
    [JsonPropertyName("targetIdentifier")]
    public required string TargetIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An ARN that represents an object returned by ListEnabledBaseline, to describe an enabled baseline.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parentIdentifier")]
    public string? ParentIdentifier { get; init; }

    [JsonPropertyName("statusSummary")]
    public required EnablementStatusSummary StatusSummary
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

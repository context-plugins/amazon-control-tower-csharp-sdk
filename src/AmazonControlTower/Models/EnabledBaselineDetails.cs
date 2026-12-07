using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonControlTower.Core.Extensions;
using AmazonControlTower.Core.Models;

namespace AmazonControlTower.Models;

public record EnabledBaselineDetails
{
    /// <summary>
    /// The ARN of the EnabledBaseline resource.
    /// </summary>
    [JsonPropertyName("arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The specific Baseline enabled as part of the EnabledBaseline resource.
    /// </summary>
    [JsonPropertyName("baselineIdentifier")]
    public required string BaselineIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The enabled version of the Baseline.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("baselineVersion")]
    public string? BaselineVersion { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("driftStatusSummary")]
    public EnabledBaselineDriftStatusSummary? DriftStatusSummary { get; init; }

    /// <summary>
    /// The target on which to enable the Baseline.
    /// </summary>
    [JsonPropertyName("targetIdentifier")]
    public required string TargetIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An ARN that represents the parent EnabledBaseline at the Organizational Unit (OU) level, from which the child EnabledBaseline inherits its configuration. The value is returned by GetEnabledBaseline.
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

    /// <summary>
    /// Shows the parameters that are applied when enabling this Baseline.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parameters")]
    public IReadOnlyList<EnabledBaselineParameterSummary>? Parameters { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EnabledBaselineDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Arn.ValueEquals(other.Arn)
            && BaselineIdentifier.ValueEquals(other.BaselineIdentifier)
            && BaselineVersion.ValueEquals(other.BaselineVersion)
            && DriftStatusSummary.ValueEquals(other.DriftStatusSummary)
            && TargetIdentifier.ValueEquals(other.TargetIdentifier)
            && ParentIdentifier.ValueEquals(other.ParentIdentifier)
            && StatusSummary.ValueEquals(other.StatusSummary)
            && Parameters.ValueEquals(other.Parameters)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Arn);
        hash.AddValue(BaselineIdentifier);
        hash.AddValue(BaselineVersion);
        hash.AddValue(DriftStatusSummary);
        hash.AddValue(TargetIdentifier);
        hash.AddValue(ParentIdentifier);
        hash.AddValue(StatusSummary);
        hash.AddValue(Parameters);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

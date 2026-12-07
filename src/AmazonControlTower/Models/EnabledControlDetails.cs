using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonControlTower.Core.Extensions;
using AmazonControlTower.Core.Models;

namespace AmazonControlTower.Models;

public record EnabledControlDetails
{
    /// <summary>
    /// The ARN of the enabled control.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// The control identifier of the enabled control. For information on how to find the controlIdentifier, see the overview page.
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

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusSummary")]
    public EnablementStatusSummary? StatusSummary { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("driftStatusSummary")]
    public DriftStatusSummary? DriftStatusSummary { get; init; }

    /// <summary>
    /// The ARN of the parent enabled control from which this control inherits its configuration, if applicable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parentIdentifier")]
    public string? ParentIdentifier { get; init; }

    /// <summary>
    /// Target Amazon Web Services Regions for the enabled control.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetRegions")]
    public IReadOnlyList<Region>? TargetRegions { get; init; }

    /// <summary>
    /// Array of EnabledControlParameter objects.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parameters")]
    public IReadOnlyList<EnabledControlParameterSummary>? Parameters { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EnabledControlDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Arn.ValueEquals(other.Arn)
            && ControlIdentifier.ValueEquals(other.ControlIdentifier)
            && TargetIdentifier.ValueEquals(other.TargetIdentifier)
            && StatusSummary.ValueEquals(other.StatusSummary)
            && DriftStatusSummary.ValueEquals(other.DriftStatusSummary)
            && ParentIdentifier.ValueEquals(other.ParentIdentifier)
            && TargetRegions.ValueEquals(other.TargetRegions)
            && Parameters.ValueEquals(other.Parameters)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Arn);
        hash.AddValue(ControlIdentifier);
        hash.AddValue(TargetIdentifier);
        hash.AddValue(StatusSummary);
        hash.AddValue(DriftStatusSummary);
        hash.AddValue(ParentIdentifier);
        hash.AddValue(TargetRegions);
        hash.AddValue(Parameters);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

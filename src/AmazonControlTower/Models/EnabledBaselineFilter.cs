using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonControlTower.Core.Extensions;
using AmazonControlTower.Core.Models;
using AmazonControlTower.Models.Enums;

namespace AmazonControlTower.Models;

public record EnabledBaselineFilter
{
    /// <summary>
    /// Identifiers for the targets of the Baseline filter operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetIdentifiers")]
    public IReadOnlyList<string>? TargetIdentifiers { get; init; }

    /// <summary>
    /// Identifiers for the Baseline objects returned as part of the filter operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("baselineIdentifiers")]
    public IReadOnlyList<string>? BaselineIdentifiers { get; init; }

    /// <summary>
    /// An optional filter that sets up a list of parentIdentifiers to filter the results of the ListEnabledBaseline output.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parentIdentifiers")]
    public IReadOnlyList<string>? ParentIdentifiers { get; init; }

    /// <summary>
    /// A list of EnablementStatus items.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statuses")]
    public IReadOnlyList<StatusEnabledBaselineFilter>? Statuses { get; init; }

    /// <summary>
    /// A list of EnabledBaselineDriftStatus items for enabled baselines.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inheritanceDriftStatuses")]
    public IReadOnlyList<InheritanceDriftStatus>? InheritanceDriftStatuses { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EnabledBaselineFilter? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TargetIdentifiers.ValueEquals(other.TargetIdentifiers)
            && BaselineIdentifiers.ValueEquals(other.BaselineIdentifiers)
            && ParentIdentifiers.ValueEquals(other.ParentIdentifiers)
            && Statuses.ValueEquals(other.Statuses)
            && InheritanceDriftStatuses.ValueEquals(other.InheritanceDriftStatuses)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TargetIdentifiers);
        hash.AddValue(BaselineIdentifiers);
        hash.AddValue(ParentIdentifiers);
        hash.AddValue(Statuses);
        hash.AddValue(InheritanceDriftStatuses);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

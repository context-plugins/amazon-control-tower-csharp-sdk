using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonControlTower.Core.Extensions;
using AmazonControlTower.Core.Models;
using AmazonControlTower.Models.Enums;

namespace AmazonControlTower.Models;

public record EnabledControlFilter
{
    /// <summary>
    /// The set of controlIdentifier returned by the filter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("controlIdentifiers")]
    public IReadOnlyList<string>? ControlIdentifiers { get; init; }

    /// <summary>
    /// A list of EnablementStatus items.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statuses")]
    public IReadOnlyList<StatusEnabledControlFilter>? Statuses { get; init; }

    /// <summary>
    /// A list of DriftStatus items.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("driftStatuses")]
    public IReadOnlyList<DriftStatusEnabledControlFilter>? DriftStatuses { get; init; }

    /// <summary>
    /// Filters enabled controls by their parent control identifiers, allowing you to find child controls of specific parent controls.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parentIdentifiers")]
    public IReadOnlyList<string>? ParentIdentifiers { get; init; }

    /// <summary>
    /// Filters enabled controls by their inheritance drift status, allowing you to find controls with specific inheritance-related drift conditions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inheritanceDriftStatuses")]
    public IReadOnlyList<InheritanceDriftStatusAwsControlTowerControlsApi>? InheritanceDriftStatuses { get; init; }

    /// <summary>
    /// Filters enabled controls by their resource drift status, allowing you to find controls with specific resource-related drift conditions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceDriftStatuses")]
    public IReadOnlyList<ResourceDriftStatus>? ResourceDriftStatuses { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EnabledControlFilter? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ControlIdentifiers.ValueEquals(other.ControlIdentifiers)
            && Statuses.ValueEquals(other.Statuses)
            && DriftStatuses.ValueEquals(other.DriftStatuses)
            && ParentIdentifiers.ValueEquals(other.ParentIdentifiers)
            && InheritanceDriftStatuses.ValueEquals(other.InheritanceDriftStatuses)
            && ResourceDriftStatuses.ValueEquals(other.ResourceDriftStatuses)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ControlIdentifiers);
        hash.AddValue(Statuses);
        hash.AddValue(DriftStatuses);
        hash.AddValue(ParentIdentifiers);
        hash.AddValue(InheritanceDriftStatuses);
        hash.AddValue(ResourceDriftStatuses);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

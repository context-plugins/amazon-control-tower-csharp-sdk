using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonControlTower.Core.Extensions;
using AmazonControlTower.Core.Models;
using AmazonControlTower.Models.Enums;

namespace AmazonControlTower.Models;

public record ControlOperationFilter
{
    /// <summary>
    /// The set of controlIdentifier returned by the filter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("controlIdentifiers")]
    public IReadOnlyList<string>? ControlIdentifiers { get; init; }

    /// <summary>
    /// The set of targetIdentifier objects returned by the filter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetIdentifiers")]
    public IReadOnlyList<string>? TargetIdentifiers { get; init; }

    /// <summary>
    /// The set controlIdentifier of enabled controls selected by the filter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enabledControlIdentifiers")]
    public IReadOnlyList<string>? EnabledControlIdentifiers { get; init; }

    /// <summary>
    /// Lists the status of control operations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statuses")]
    public IReadOnlyList<StatusControlOperationFilter>? Statuses { get; init; }

    /// <summary>
    /// The set of ControlOperation objects returned by the filter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("controlOperationTypes")]
    public IReadOnlyList<ControlOperationType>? ControlOperationTypes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ControlOperationFilter? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ControlIdentifiers.ValueEquals(other.ControlIdentifiers)
            && TargetIdentifiers.ValueEquals(other.TargetIdentifiers)
            && EnabledControlIdentifiers.ValueEquals(other.EnabledControlIdentifiers)
            && Statuses.ValueEquals(other.Statuses)
            && ControlOperationTypes.ValueEquals(other.ControlOperationTypes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ControlIdentifiers);
        hash.AddValue(TargetIdentifiers);
        hash.AddValue(EnabledControlIdentifiers);
        hash.AddValue(Statuses);
        hash.AddValue(ControlOperationTypes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonControlTower.Core.Extensions;
using AmazonControlTower.Core.Models;

namespace AmazonControlTower.Models;

public record UpdateEnabledBaselineRequest
{
    /// <summary>
    /// Specifies the new Baseline version, to which the EnabledBaseline should be updated.
    /// </summary>
    [JsonPropertyName("baselineVersion")]
    public required string BaselineVersion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Parameters to apply when making an update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parameters")]
    public IReadOnlyList<EnabledBaselineParameter>? Parameters { get; init; }

    /// <summary>
    /// Specifies the EnabledBaseline resource to be updated.
    /// </summary>
    [JsonPropertyName("enabledBaselineIdentifier")]
    public required string EnabledBaselineIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateEnabledBaselineRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BaselineVersion.ValueEquals(other.BaselineVersion)
            && Parameters.ValueEquals(other.Parameters)
            && EnabledBaselineIdentifier.ValueEquals(other.EnabledBaselineIdentifier)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BaselineVersion);
        hash.AddValue(Parameters);
        hash.AddValue(EnabledBaselineIdentifier);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

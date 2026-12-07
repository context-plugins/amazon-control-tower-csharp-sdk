using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonControlTower.Core.Extensions;
using AmazonControlTower.Core.Models;

namespace AmazonControlTower.Models;

public record EnableBaselineRequest
{
    /// <summary>
    /// The specific version to be enabled of the specified baseline.
    /// </summary>
    [JsonPropertyName("baselineVersion")]
    public required string BaselineVersion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of key-value objects that specify enablement parameters, where key is a string and value is a document of any type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parameters")]
    public IReadOnlyList<EnabledBaselineParameter>? Parameters { get; init; }

    /// <summary>
    /// The ARN of the baseline to be enabled.
    /// </summary>
    [JsonPropertyName("baselineIdentifier")]
    public required string BaselineIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the target on which the baseline will be enabled. Only OUs are supported as targets.
    /// </summary>
    [JsonPropertyName("targetIdentifier")]
    public required string TargetIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Tags associated with input to EnableBaseline.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EnableBaselineRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BaselineVersion.ValueEquals(other.BaselineVersion)
            && Parameters.ValueEquals(other.Parameters)
            && BaselineIdentifier.ValueEquals(other.BaselineIdentifier)
            && TargetIdentifier.ValueEquals(other.TargetIdentifier)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BaselineVersion);
        hash.AddValue(Parameters);
        hash.AddValue(BaselineIdentifier);
        hash.AddValue(TargetIdentifier);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonControlTower.Core.Extensions;
using AmazonControlTower.Core.Models;

namespace AmazonControlTower.Models;

public record UpdateEnabledControlRequest
{
    /// <summary>
    /// A key/value pair, where Key is of type String and Value is of type Document.
    /// </summary>
    [JsonPropertyName("parameters")]
    public required IReadOnlyList<EnabledControlParameter> Parameters
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the enabled control that will be updated.
    /// </summary>
    [JsonPropertyName("enabledControlIdentifier")]
    public required string EnabledControlIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateEnabledControlRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Parameters.ValueEquals(other.Parameters)
            && EnabledControlIdentifier.ValueEquals(other.EnabledControlIdentifier)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Parameters);
        hash.AddValue(EnabledControlIdentifier);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

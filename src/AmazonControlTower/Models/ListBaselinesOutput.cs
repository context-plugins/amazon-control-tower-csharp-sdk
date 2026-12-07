using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonControlTower.Core.Extensions;
using AmazonControlTower.Core.Models;

namespace AmazonControlTower.Models;

public record ListBaselinesOutput
{
    /// <summary>
    /// A list of Baseline object details.
    /// </summary>
    [JsonPropertyName("baselines")]
    public required IReadOnlyList<BaselineSummary> Baselines
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A pagination token.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListBaselinesOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Baselines.ValueEquals(other.Baselines)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Baselines);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

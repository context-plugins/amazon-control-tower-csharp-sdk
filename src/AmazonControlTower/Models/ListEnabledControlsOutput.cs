using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonControlTower.Core.Extensions;
using AmazonControlTower.Core.Models;

namespace AmazonControlTower.Models;

public record ListEnabledControlsOutput
{
    /// <summary>
    /// Lists the controls enabled by Amazon Web Services Control Tower on the specified organizational unit and the accounts it contains.
    /// </summary>
    [JsonPropertyName("enabledControls")]
    public required IReadOnlyList<EnabledControlSummary> EnabledControls
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Retrieves the next page of results. If the string is empty, the response is the end of the results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListEnabledControlsOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EnabledControls.ValueEquals(other.EnabledControls)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EnabledControls);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

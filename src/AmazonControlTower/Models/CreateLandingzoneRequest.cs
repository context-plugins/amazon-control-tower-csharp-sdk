using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonControlTower.Core.Extensions;
using AmazonControlTower.Core.Models;
using AmazonControlTower.Models.Enums;

namespace AmazonControlTower.Models;

public record CreateLandingzoneRequest
{
    /// <summary>
    /// The landing zone version, for example, 3.0.
    /// </summary>
    [JsonPropertyName("version")]
    public required string Version
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies the types of remediation actions to apply when creating the landing zone, such as automatic drift correction or compliance enforcement.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("remediationTypes")]
    public IReadOnlyList<RemediationType>? RemediationTypes { get; init; }

    /// <summary>
    /// Tags to be applied to the landing zone.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The manifest JSON file is a text file that describes your Amazon Web Services resources. For examples, review Launch your landing zone.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("manifest")]
    public IReadOnlyDictionary<string, JsonElement>? Manifest
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateLandingzoneRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Version.ValueEquals(other.Version)
            && RemediationTypes.ValueEquals(other.RemediationTypes)
            && Tags.ValueEquals(other.Tags)
            && Manifest.ValueEquals(other.Manifest)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Version);
        hash.AddValue(RemediationTypes);
        hash.AddValue(Tags);
        hash.AddValue(Manifest);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

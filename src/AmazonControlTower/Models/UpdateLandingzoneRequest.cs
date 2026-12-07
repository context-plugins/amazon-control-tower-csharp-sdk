using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonControlTower.Core.Extensions;
using AmazonControlTower.Core.Models;
using AmazonControlTower.Models.Enums;

namespace AmazonControlTower.Models;

public record UpdateLandingzoneRequest
{
    /// <summary>
    /// The landing zone version, for example, 3.2.
    /// </summary>
    [JsonPropertyName("version")]
    public required string Version
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies the types of remediation actions to apply when updating the landing zone configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("remediationTypes")]
    public IReadOnlyList<RemediationType>? RemediationTypes { get; init; }

    /// <summary>
    /// The unique identifier of the landing zone.
    /// </summary>
    [JsonPropertyName("landingZoneIdentifier")]
    public required string LandingZoneIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The manifest file (JSON) is a text file that describes your Amazon Web Services resources. For an example, review Launch your landing zone. The example manifest file contains each of the available parameters. The schema for the landing zone's JSON manifest file is not published, by design.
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

    public virtual bool Equals(UpdateLandingzoneRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Version.ValueEquals(other.Version)
            && RemediationTypes.ValueEquals(other.RemediationTypes)
            && LandingZoneIdentifier.ValueEquals(other.LandingZoneIdentifier)
            && Manifest.ValueEquals(other.Manifest)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Version);
        hash.AddValue(RemediationTypes);
        hash.AddValue(LandingZoneIdentifier);
        hash.AddValue(Manifest);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

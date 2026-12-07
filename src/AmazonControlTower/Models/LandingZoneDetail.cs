using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonControlTower.Core.Extensions;
using AmazonControlTower.Core.Models;
using AmazonControlTower.Models.Enums;

namespace AmazonControlTower.Models;

public record LandingZoneDetail
{
    /// <summary>
    /// The landing zone's current deployed version.
    /// </summary>
    [JsonPropertyName("version")]
    public required string Version
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The types of remediation actions configured for the landing zone, such as automatic drift correction or compliance enforcement.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("remediationTypes")]
    public IReadOnlyList<RemediationType>? RemediationTypes { get; init; }

    /// <summary>
    /// The ARN of the landing zone.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// The landing zone deployment status. One of ACTIVE, PROCESSING, FAILED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusLandingZoneDetail? Status { get; init; }

    /// <summary>
    /// The latest available version of the landing zone.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("latestAvailableVersion")]
    public string? LatestAvailableVersion { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("driftStatus")]
    public LandingZoneDriftStatusSummary? DriftStatus { get; init; }

    /// <summary>
    /// The landing zone manifest JSON text file that specifies the landing zone configurations.
    /// </summary>
    [JsonPropertyName("manifest")]
    public required IReadOnlyDictionary<string, JsonElement> Manifest
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(LandingZoneDetail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Version.ValueEquals(other.Version)
            && RemediationTypes.ValueEquals(other.RemediationTypes)
            && Arn.ValueEquals(other.Arn)
            && Status.ValueEquals(other.Status)
            && LatestAvailableVersion.ValueEquals(other.LatestAvailableVersion)
            && DriftStatus.ValueEquals(other.DriftStatus)
            && Manifest.ValueEquals(other.Manifest)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Version);
        hash.AddValue(RemediationTypes);
        hash.AddValue(Arn);
        hash.AddValue(Status);
        hash.AddValue(LatestAvailableVersion);
        hash.AddValue(DriftStatus);
        hash.AddValue(Manifest);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

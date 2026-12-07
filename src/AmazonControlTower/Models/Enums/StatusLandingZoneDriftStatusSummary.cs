using System;
using System.Text.Json.Serialization;
using AmazonControlTower.Core.Enum;

namespace AmazonControlTower.Models.Enums;

/// <summary>
/// The drift status of the landing zone. Valid values: DRIFTED: The landing zone deployed in this configuration does not match the configuration that Amazon Web Services Control Tower expected. IN_SYNC: The landing zone deployed in this configuration matches the configuration that Amazon Web Services Control Tower expected.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusLandingZoneDriftStatusSummary>))]
public sealed class StatusLandingZoneDriftStatusSummary : OpenStringEnum<StatusLandingZoneDriftStatusSummary>
{
    private StatusLandingZoneDriftStatusSummary(string value) : base(value)
    {
    }

    public static readonly StatusLandingZoneDriftStatusSummary Drifted = new("DRIFTED");

    public static readonly StatusLandingZoneDriftStatusSummary InSync = new("IN_SYNC");

    public TResult Match<TResult>(Func<TResult> onDrifted, Func<TResult> onInSync, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Drifted => onDrifted(),
            _ when this == InSync => onInSync(),
            _ => otherwise(Value)
        };

    public void Match(Action onDrifted, Action onInSync, Action<string> otherwise)
    {
        if (this == Drifted) onDrifted();
        else if (this == InSync) onInSync();
        else otherwise(Value);
    }
}

using System;
using System.Text.Json.Serialization;
using AmazonControlTower.Core.Enum;

namespace AmazonControlTower.Models.Enums;

/// <summary>
/// The drift status of the enabled control. Valid values: DRIFTED: The enabledControl deployed in this configuration doesn’t match the configuration that Amazon Web Services Control Tower expected. IN_SYNC: The enabledControl deployed in this configuration matches the configuration that Amazon Web Services Control Tower expected. NOT_CHECKING: Amazon Web Services Control Tower does not check drift for this enabled control. Drift is not supported for the control type. UNKNOWN: Amazon Web Services Control Tower is not able to check the drift status for the enabled control.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DriftStatus>))]
public sealed class DriftStatus : OpenStringEnum<DriftStatus>
{
    private DriftStatus(string value) : base(value)
    {
    }

    public static readonly DriftStatus Drifted = new("DRIFTED");

    public static readonly DriftStatus InSync = new("IN_SYNC");

    public static readonly DriftStatus NotChecking = new("NOT_CHECKING");

    public static readonly DriftStatus Unknown = new("UNKNOWN");

    public TResult Match<TResult>(Func<TResult> onDrifted,
        Func<TResult> onInSync,
        Func<TResult> onNotChecking,
        Func<TResult> onUnknown,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Drifted => onDrifted(),
            _ when this == InSync => onInSync(),
            _ when this == NotChecking => onNotChecking(),
            _ when this == Unknown => onUnknown(),
            _ => otherwise(Value)
        };

    public void Match(Action onDrifted,
        Action onInSync,
        Action onNotChecking,
        Action onUnknown,
        Action<string> otherwise)
    {
        if (this == Drifted) onDrifted();
        else if (this == InSync) onInSync();
        else if (this == NotChecking) onNotChecking();
        else if (this == Unknown) onUnknown();
        else otherwise(Value);
    }
}

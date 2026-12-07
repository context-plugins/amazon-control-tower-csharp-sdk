using System;
using System.Text.Json.Serialization;
using AmazonControlTower.Core.Enum;

namespace AmazonControlTower.Models.Enums;

/// <summary>
/// The status of inheritance drift for the enabled control, indicating whether inheritance configuration matches expectations.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusEnabledControlInheritanceDrift>))]
public sealed class StatusEnabledControlInheritanceDrift : OpenStringEnum<StatusEnabledControlInheritanceDrift>
{
    private StatusEnabledControlInheritanceDrift(string value) : base(value)
    {
    }

    public static readonly StatusEnabledControlInheritanceDrift Drifted = new("DRIFTED");

    public static readonly StatusEnabledControlInheritanceDrift InSync = new("IN_SYNC");

    public static readonly StatusEnabledControlInheritanceDrift NotChecking = new("NOT_CHECKING");

    public static readonly StatusEnabledControlInheritanceDrift Unknown = new("UNKNOWN");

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

using System;
using System.Text.Json.Serialization;
using AmazonControlTower.Core.Enum;

namespace AmazonControlTower.Models.Enums;

/// <summary>
/// The status of resource drift for the enabled control, indicating whether the underlying resources match the expected configuration.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusEnabledControlResourceDrift>))]
public sealed class StatusEnabledControlResourceDrift : OpenStringEnum<StatusEnabledControlResourceDrift>
{
    private StatusEnabledControlResourceDrift(string value) : base(value)
    {
    }

    public static readonly StatusEnabledControlResourceDrift Drifted = new("DRIFTED");

    public static readonly StatusEnabledControlResourceDrift InSync = new("IN_SYNC");

    public static readonly StatusEnabledControlResourceDrift NotChecking = new("NOT_CHECKING");

    public static readonly StatusEnabledControlResourceDrift Unknown = new("UNKNOWN");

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

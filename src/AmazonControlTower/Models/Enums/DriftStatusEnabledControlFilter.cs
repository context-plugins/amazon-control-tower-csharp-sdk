using System;
using System.Text.Json.Serialization;
using AmazonControlTower.Core.Enum;

namespace AmazonControlTower.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<DriftStatusEnabledControlFilter>))]
public sealed class DriftStatusEnabledControlFilter : OpenStringEnum<DriftStatusEnabledControlFilter>
{
    private DriftStatusEnabledControlFilter(string value) : base(value)
    {
    }

    public static readonly DriftStatusEnabledControlFilter Drifted = new("DRIFTED");

    public static readonly DriftStatusEnabledControlFilter InSync = new("IN_SYNC");

    public static readonly DriftStatusEnabledControlFilter NotChecking = new("NOT_CHECKING");

    public static readonly DriftStatusEnabledControlFilter Unknown = new("UNKNOWN");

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

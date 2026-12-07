using System;
using System.Text.Json.Serialization;
using AmazonControlTower.Core.Enum;

namespace AmazonControlTower.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ResourceDriftStatus>))]
public sealed class ResourceDriftStatus : OpenStringEnum<ResourceDriftStatus>
{
    private ResourceDriftStatus(string value) : base(value)
    {
    }

    public static readonly ResourceDriftStatus Drifted = new("DRIFTED");

    public static readonly ResourceDriftStatus InSync = new("IN_SYNC");

    public static readonly ResourceDriftStatus NotChecking = new("NOT_CHECKING");

    public static readonly ResourceDriftStatus Unknown = new("UNKNOWN");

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

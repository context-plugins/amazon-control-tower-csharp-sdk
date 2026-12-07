using System;
using System.Text.Json.Serialization;
using AmazonControlTower.Core.Enum;

namespace AmazonControlTower.Models.Enums;

/// <summary>
/// The inheritance drift status for enabled baselines.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusEnabledBaselineInheritanceDrift>))]
public sealed class StatusEnabledBaselineInheritanceDrift : OpenStringEnum<StatusEnabledBaselineInheritanceDrift>
{
    private StatusEnabledBaselineInheritanceDrift(string value) : base(value)
    {
    }

    public static readonly StatusEnabledBaselineInheritanceDrift InSync = new("IN_SYNC");

    public static readonly StatusEnabledBaselineInheritanceDrift Drifted = new("DRIFTED");

    public TResult Match<TResult>(Func<TResult> onInSync, Func<TResult> onDrifted, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InSync => onInSync(),
            _ when this == Drifted => onDrifted(),
            _ => otherwise(Value)
        };

    public void Match(Action onInSync, Action onDrifted, Action<string> otherwise)
    {
        if (this == InSync) onInSync();
        else if (this == Drifted) onDrifted();
        else otherwise(Value);
    }
}

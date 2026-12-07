using System;
using System.Text.Json.Serialization;
using AmazonControlTower.Core.Enum;

namespace AmazonControlTower.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<InheritanceDriftStatus>))]
public sealed class InheritanceDriftStatus : OpenStringEnum<InheritanceDriftStatus>
{
    private InheritanceDriftStatus(string value) : base(value)
    {
    }

    public static readonly InheritanceDriftStatus InSync = new("IN_SYNC");

    public static readonly InheritanceDriftStatus Drifted = new("DRIFTED");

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

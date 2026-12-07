using System;
using System.Text.Json.Serialization;
using AmazonControlTower.Core.Enum;

namespace AmazonControlTower.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusEnabledControlFilter>))]
public sealed class StatusEnabledControlFilter : OpenStringEnum<StatusEnabledControlFilter>
{
    private StatusEnabledControlFilter(string value) : base(value)
    {
    }

    public static readonly StatusEnabledControlFilter Succeeded = new("SUCCEEDED");

    public static readonly StatusEnabledControlFilter Failed = new("FAILED");

    public static readonly StatusEnabledControlFilter UnderChange = new("UNDER_CHANGE");

    public TResult Match<TResult>(Func<TResult> onSucceeded,
        Func<TResult> onFailed,
        Func<TResult> onUnderChange,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Succeeded => onSucceeded(),
            _ when this == Failed => onFailed(),
            _ when this == UnderChange => onUnderChange(),
            _ => otherwise(Value)
        };

    public void Match(Action onSucceeded, Action onFailed, Action onUnderChange, Action<string> otherwise)
    {
        if (this == Succeeded) onSucceeded();
        else if (this == Failed) onFailed();
        else if (this == UnderChange) onUnderChange();
        else otherwise(Value);
    }
}

using System;
using System.Text.Json.Serialization;
using AmazonControlTower.Core.Enum;

namespace AmazonControlTower.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusLandingZoneOperationFilter>))]
public sealed class StatusLandingZoneOperationFilter : OpenStringEnum<StatusLandingZoneOperationFilter>
{
    private StatusLandingZoneOperationFilter(string value) : base(value)
    {
    }

    public static readonly StatusLandingZoneOperationFilter Succeeded = new("SUCCEEDED");

    public static readonly StatusLandingZoneOperationFilter Failed = new("FAILED");

    public static readonly StatusLandingZoneOperationFilter InProgress = new("IN_PROGRESS");

    public TResult Match<TResult>(Func<TResult> onSucceeded,
        Func<TResult> onFailed,
        Func<TResult> onInProgress,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Succeeded => onSucceeded(),
            _ when this == Failed => onFailed(),
            _ when this == InProgress => onInProgress(),
            _ => otherwise(Value)
        };

    public void Match(Action onSucceeded, Action onFailed, Action onInProgress, Action<string> otherwise)
    {
        if (this == Succeeded) onSucceeded();
        else if (this == Failed) onFailed();
        else if (this == InProgress) onInProgress();
        else otherwise(Value);
    }
}

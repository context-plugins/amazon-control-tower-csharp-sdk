using System;
using System.Text.Json.Serialization;
using AmazonControlTower.Core.Enum;

namespace AmazonControlTower.Models.Enums;

/// <summary>
/// The status of the landing zone operation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusLandingZoneOperationSummary>))]
public sealed class StatusLandingZoneOperationSummary : OpenStringEnum<StatusLandingZoneOperationSummary>
{
    private StatusLandingZoneOperationSummary(string value) : base(value)
    {
    }

    public static readonly StatusLandingZoneOperationSummary Succeeded = new("SUCCEEDED");

    public static readonly StatusLandingZoneOperationSummary Failed = new("FAILED");

    public static readonly StatusLandingZoneOperationSummary InProgress = new("IN_PROGRESS");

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

using System;
using System.Text.Json.Serialization;
using AmazonControlTower.Core.Enum;

namespace AmazonControlTower.Models.Enums;

/// <summary>
/// One of IN_PROGRESS, SUCEEDED, or FAILED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsControlTowerControlsApi>))]
public sealed class StatusAwsControlTowerControlsApi : OpenStringEnum<StatusAwsControlTowerControlsApi>
{
    private StatusAwsControlTowerControlsApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsControlTowerControlsApi Succeeded = new("SUCCEEDED");

    public static readonly StatusAwsControlTowerControlsApi Failed = new("FAILED");

    public static readonly StatusAwsControlTowerControlsApi InProgress = new("IN_PROGRESS");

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

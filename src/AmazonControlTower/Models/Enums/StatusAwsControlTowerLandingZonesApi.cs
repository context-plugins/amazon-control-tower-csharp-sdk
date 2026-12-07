using System;
using System.Text.Json.Serialization;
using AmazonControlTower.Core.Enum;

namespace AmazonControlTower.Models.Enums;

/// <summary>
/// Valid values: SUCCEEDED: The landing zone operation succeeded. IN_PROGRESS: The landing zone operation is in progress. FAILED: The landing zone operation failed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsControlTowerLandingZonesApi>))]
public sealed class StatusAwsControlTowerLandingZonesApi : OpenStringEnum<StatusAwsControlTowerLandingZonesApi>
{
    private StatusAwsControlTowerLandingZonesApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsControlTowerLandingZonesApi Succeeded = new("SUCCEEDED");

    public static readonly StatusAwsControlTowerLandingZonesApi Failed = new("FAILED");

    public static readonly StatusAwsControlTowerLandingZonesApi InProgress = new("IN_PROGRESS");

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

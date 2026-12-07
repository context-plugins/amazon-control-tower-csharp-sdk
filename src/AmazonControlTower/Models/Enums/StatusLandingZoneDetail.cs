using System;
using System.Text.Json.Serialization;
using AmazonControlTower.Core.Enum;

namespace AmazonControlTower.Models.Enums;

/// <summary>
/// The landing zone deployment status. One of ACTIVE, PROCESSING, FAILED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusLandingZoneDetail>))]
public sealed class StatusLandingZoneDetail : OpenStringEnum<StatusLandingZoneDetail>
{
    private StatusLandingZoneDetail(string value) : base(value)
    {
    }

    public static readonly StatusLandingZoneDetail Active = new("ACTIVE");

    public static readonly StatusLandingZoneDetail Processing = new("PROCESSING");

    public static readonly StatusLandingZoneDetail Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onProcessing,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Processing => onProcessing(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onProcessing, Action onFailed, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Processing) onProcessing();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}

using System;
using System.Text.Json.Serialization;
using AmazonControlTower.Core.Enum;

namespace AmazonControlTower.Models.Enums;

/// <summary>
/// The landing zone operation type. Valid values: DELETE: The DeleteLandingZone operation. CREATE: The CreateLandingZone operation. UPDATE: The UpdateLandingZone operation. RESET: The ResetLandingZone operation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OperationTypeAwsControlTowerLandingZonesApi>))]
public sealed class OperationTypeAwsControlTowerLandingZonesApi : OpenStringEnum<OperationTypeAwsControlTowerLandingZonesApi>
{
    private OperationTypeAwsControlTowerLandingZonesApi(string value) : base(value)
    {
    }

    public static readonly OperationTypeAwsControlTowerLandingZonesApi Delete = new("DELETE");

    public static readonly OperationTypeAwsControlTowerLandingZonesApi Create = new("CREATE");

    public static readonly OperationTypeAwsControlTowerLandingZonesApi Update = new("UPDATE");

    public static readonly OperationTypeAwsControlTowerLandingZonesApi Reset = new("RESET");

    public TResult Match<TResult>(Func<TResult> onDelete,
        Func<TResult> onCreate,
        Func<TResult> onUpdate,
        Func<TResult> onReset,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Delete => onDelete(),
            _ when this == Create => onCreate(),
            _ when this == Update => onUpdate(),
            _ when this == Reset => onReset(),
            _ => otherwise(Value)
        };

    public void Match(Action onDelete, Action onCreate, Action onUpdate, Action onReset, Action<string> otherwise)
    {
        if (this == Delete) onDelete();
        else if (this == Create) onCreate();
        else if (this == Update) onUpdate();
        else if (this == Reset) onReset();
        else otherwise(Value);
    }
}

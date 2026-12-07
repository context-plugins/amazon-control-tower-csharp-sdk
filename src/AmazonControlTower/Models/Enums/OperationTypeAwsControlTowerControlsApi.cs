using System;
using System.Text.Json.Serialization;
using AmazonControlTower.Core.Enum;

namespace AmazonControlTower.Models.Enums;

/// <summary>
/// One of ENABLE_CONTROL or DISABLE_CONTROL.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OperationTypeAwsControlTowerControlsApi>))]
public sealed class OperationTypeAwsControlTowerControlsApi : OpenStringEnum<OperationTypeAwsControlTowerControlsApi>
{
    private OperationTypeAwsControlTowerControlsApi(string value) : base(value)
    {
    }

    public static readonly OperationTypeAwsControlTowerControlsApi EnableControl = new("ENABLE_CONTROL");

    public static readonly OperationTypeAwsControlTowerControlsApi DisableControl = new("DISABLE_CONTROL");

    public static readonly OperationTypeAwsControlTowerControlsApi UpdateEnabledControl = new("UPDATE_ENABLED_CONTROL");

    public static readonly OperationTypeAwsControlTowerControlsApi ResetEnabledControl = new("RESET_ENABLED_CONTROL");

    public TResult Match<TResult>(Func<TResult> onEnableControl,
        Func<TResult> onDisableControl,
        Func<TResult> onUpdateEnabledControl,
        Func<TResult> onResetEnabledControl,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == EnableControl => onEnableControl(),
            _ when this == DisableControl => onDisableControl(),
            _ when this == UpdateEnabledControl => onUpdateEnabledControl(),
            _ when this == ResetEnabledControl => onResetEnabledControl(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnableControl,
        Action onDisableControl,
        Action onUpdateEnabledControl,
        Action onResetEnabledControl,
        Action<string> otherwise)
    {
        if (this == EnableControl) onEnableControl();
        else if (this == DisableControl) onDisableControl();
        else if (this == UpdateEnabledControl) onUpdateEnabledControl();
        else if (this == ResetEnabledControl) onResetEnabledControl();
        else otherwise(Value);
    }
}

using System;
using System.Text.Json.Serialization;
using AmazonControlTower.Core.Enum;

namespace AmazonControlTower.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ControlOperationType>))]
public sealed class ControlOperationType : OpenStringEnum<ControlOperationType>
{
    private ControlOperationType(string value) : base(value)
    {
    }

    public static readonly ControlOperationType EnableControl = new("ENABLE_CONTROL");

    public static readonly ControlOperationType DisableControl = new("DISABLE_CONTROL");

    public static readonly ControlOperationType UpdateEnabledControl = new("UPDATE_ENABLED_CONTROL");

    public static readonly ControlOperationType ResetEnabledControl = new("RESET_ENABLED_CONTROL");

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

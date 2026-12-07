using System;
using System.Text.Json.Serialization;
using AmazonControlTower.Core.Enum;

namespace AmazonControlTower.Models.Enums;

/// <summary>
/// An enumerated type (enum) with possible values of ENABLE_BASELINE, DISABLE_BASELINE, UPDATE_ENABLED_BASELINE, or RESET_ENABLED_BASELINE.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OperationType>))]
public sealed class OperationType : OpenStringEnum<OperationType>
{
    private OperationType(string value) : base(value)
    {
    }

    public static readonly OperationType EnableBaseline = new("ENABLE_BASELINE");

    public static readonly OperationType DisableBaseline = new("DISABLE_BASELINE");

    public static readonly OperationType UpdateEnabledBaseline = new("UPDATE_ENABLED_BASELINE");

    public static readonly OperationType ResetEnabledBaseline = new("RESET_ENABLED_BASELINE");

    public TResult Match<TResult>(Func<TResult> onEnableBaseline,
        Func<TResult> onDisableBaseline,
        Func<TResult> onUpdateEnabledBaseline,
        Func<TResult> onResetEnabledBaseline,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == EnableBaseline => onEnableBaseline(),
            _ when this == DisableBaseline => onDisableBaseline(),
            _ when this == UpdateEnabledBaseline => onUpdateEnabledBaseline(),
            _ when this == ResetEnabledBaseline => onResetEnabledBaseline(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnableBaseline,
        Action onDisableBaseline,
        Action onUpdateEnabledBaseline,
        Action onResetEnabledBaseline,
        Action<string> otherwise)
    {
        if (this == EnableBaseline) onEnableBaseline();
        else if (this == DisableBaseline) onDisableBaseline();
        else if (this == UpdateEnabledBaseline) onUpdateEnabledBaseline();
        else if (this == ResetEnabledBaseline) onResetEnabledBaseline();
        else otherwise(Value);
    }
}

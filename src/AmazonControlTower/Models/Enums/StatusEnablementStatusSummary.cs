using System;
using System.Text.Json.Serialization;
using AmazonControlTower.Core.Enum;

namespace AmazonControlTower.Models.Enums;

/// <summary>
/// The deployment status of the enabled resource. Valid values: SUCCEEDED: The EnabledControl or EnabledBaseline configuration was deployed successfully. UNDER_CHANGE: The EnabledControl or EnabledBaseline configuration is changing. FAILED: The EnabledControl or EnabledBaseline configuration failed to deploy.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusEnablementStatusSummary>))]
public sealed class StatusEnablementStatusSummary : OpenStringEnum<StatusEnablementStatusSummary>
{
    private StatusEnablementStatusSummary(string value) : base(value)
    {
    }

    public static readonly StatusEnablementStatusSummary Succeeded = new("SUCCEEDED");

    public static readonly StatusEnablementStatusSummary Failed = new("FAILED");

    public static readonly StatusEnablementStatusSummary UnderChange = new("UNDER_CHANGE");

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

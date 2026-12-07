using System;
using System.Text.Json.Serialization;
using AmazonControlTower.Core.Enum;

namespace AmazonControlTower.Models.Enums;

/// <summary>
/// The status of the specified control operation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusControlOperationSummary>))]
public sealed class StatusControlOperationSummary : OpenStringEnum<StatusControlOperationSummary>
{
    private StatusControlOperationSummary(string value) : base(value)
    {
    }

    public static readonly StatusControlOperationSummary Succeeded = new("SUCCEEDED");

    public static readonly StatusControlOperationSummary Failed = new("FAILED");

    public static readonly StatusControlOperationSummary InProgress = new("IN_PROGRESS");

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

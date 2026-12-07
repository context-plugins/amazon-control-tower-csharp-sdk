using System;
using System.Text.Json.Serialization;
using AmazonControlTower.Core.Enum;

namespace AmazonControlTower.Models.Enums;

/// <summary>
/// The type of the landing zone operation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OperationTypeLandingZoneOperationSummary>))]
public sealed class OperationTypeLandingZoneOperationSummary : OpenStringEnum<OperationTypeLandingZoneOperationSummary>
{
    private OperationTypeLandingZoneOperationSummary(string value) : base(value)
    {
    }

    public static readonly OperationTypeLandingZoneOperationSummary Delete = new("DELETE");

    public static readonly OperationTypeLandingZoneOperationSummary Create = new("CREATE");

    public static readonly OperationTypeLandingZoneOperationSummary Update = new("UPDATE");

    public static readonly OperationTypeLandingZoneOperationSummary Reset = new("RESET");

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

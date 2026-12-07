using System;
using System.Text.Json.Serialization;
using AmazonControlTower.Core.Enum;

namespace AmazonControlTower.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<RemediationType>))]
public sealed class RemediationType : OpenStringEnum<RemediationType>
{
    private RemediationType(string value) : base(value)
    {
    }

    public static readonly RemediationType InheritanceDrift = new("INHERITANCE_DRIFT");

    public TResult Match<TResult>(Func<TResult> onInheritanceDrift, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InheritanceDrift => onInheritanceDrift(),
            _ => otherwise(Value)
        };

    public void Match(Action onInheritanceDrift, Action<string> otherwise)
    {
        if (this == InheritanceDrift) onInheritanceDrift();
        else otherwise(Value);
    }
}

using System;
using System.Text.Json.Serialization;
using AmazonControlTower.Core.Models;

namespace AmazonControlTower.Models;

public record ResetEnabledControlOutput
{
    /// <summary>
    /// The operation identifier for this ResetEnabledControl operation.
    /// </summary>
    [JsonPropertyName("operationIdentifier")]
    public required string OperationIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

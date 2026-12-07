using System.Text.Json.Serialization;
using AmazonControlTower.Core.Models;

namespace AmazonControlTower.Models;

public record ListEnabledControlsRequest
{
    /// <summary>
    /// The ARN of the target. The value depends on the target type: Organizational unit (OU) – Specify the ARN of the OU. Account – Specify the ARN of the account. For information on how to find the targetIdentifier, see the overview page.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetIdentifier")]
    public string? TargetIdentifier { get; init; }

    /// <summary>
    /// The token to continue the list from a previous API call with the same parameters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// How many results to return per API call.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxResults")]
    public int? MaxResults { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filter")]
    public EnabledControlFilter? Filter { get; init; }

    /// <summary>
    /// Specifies whether to include enabled controls from child organizational units and child accounts in the response.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("includeChildren")]
    public bool? IncludeChildren { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

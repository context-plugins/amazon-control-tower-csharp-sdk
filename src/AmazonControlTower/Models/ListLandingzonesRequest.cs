using System.Text.Json.Serialization;
using AmazonControlTower.Core.Models;

namespace AmazonControlTower.Models;

public record ListLandingzonesRequest
{
    /// <summary>
    /// The token to continue the list from a previous API call with the same parameters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of returned landing zone ARNs, which is one.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxResults")]
    public int? MaxResults { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
